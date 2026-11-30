'use client'
import { api } from "@/lib/api";
import { useAuthContext } from "@/context/AuthContext";
import { useRouter } from "next/navigation";
import { createContext, useContext, useEffect, useRef, useState } from "react";
import { orderTotals, toCents } from "@/lib/format";
import toast from "react-hot-toast";

export const AppContext = createContext();

export const useAppContext = () => {
    return useContext(AppContext)
}

export const AppContextProvider = (props) => {

    const currency = process.env.NEXT_PUBLIC_CURRENCY
    const router = useRouter()
    const auth = useAuthContext()

    const [products, setProducts] = useState([])
    const [userData, setUserData] = useState(null)
    const [isSeller, setIsSeller] = useState(false)
    const [userLoaded, setUserLoaded] = useState(false) // /api/me answered (or skipped) for this session
    // Cart as { [productId]: quantity }, loaded from and saved to the API.
    const [cartItems, setCartItems] = useState({})
    // cartRef always holds the latest cart, and cartQueue runs cart requests
    // one at a time in click order (the first is the initial load), so quick
    // clicks can't send stale quantities or finish out of order.
    const cartRef = useRef({})
    const cartQueue = useRef(Promise.resolve())
    // The current session, so responses that arrive after a sign-in/out are ignored.
    const sessionRef = useRef(auth.sessionKey)
    sessionRef.current = auth.sessionKey

    const fetchProductData = async () => {
        try {
            setProducts(await api.listProducts())
        } catch (error) {
            toast.error(`Couldn't load products: ${error.message}`)
        }
    }

    const fetchUserData = async () => {
        const session = auth.sessionKey
        if (!auth.isSignedIn) {
            setUserData(null)
            setIsSeller(false)
            setUserLoaded(true)
            return
        }
        try {
            const me = await api.getMe()
            if (sessionRef.current !== session) return
            setUserData(me)
            setIsSeller(me.isSeller)
        } catch (error) {
            if (sessionRef.current !== session) return
            setUserData(null)
            setIsSeller(false)
            if (error.status === 401 && auth.mode === "dev") {
                toast("Your sign-in expired. Please sign in again.")
                auth.signOut()
            } else if (error.status === 401) {
                toast.error("The API didn't accept your sign-in. If Clerk was just set up, check the session token claims (docs/clerk-setup.md).")
            } else {
                toast.error(`Couldn't load your account: ${error.message}`)
            }
        } finally {
            if (sessionRef.current === session) setUserLoaded(true)
        }
    }

    const applyCart = (next) => {
        cartRef.current = next
        setCartItems(next)
    }

    const enqueueCart = (task) => {
        const run = cartQueue.current.then(task, task)
        cartQueue.current = run.catch(() => {})
        return run
    }

    const fetchCart = () => {
        const session = auth.sessionKey
        return enqueueCart(async () => {
            try {
                const cart = await api.getCart()
                if (sessionRef.current !== session) return
                applyCart(Object.fromEntries(cart.items.map((item) => [item.productId, item.quantity])))
            } catch {
                if (sessionRef.current === session) applyCart({})
            }
        })
    }

    // Sets an item's quantity (computed from the latest cart when the request
    // runs). Resolves to true if the API accepted it. The API sets, not adds,
    // so on success the cart holds exactly the quantity sent.
    const changeCart = (itemId, computeQuantity) => {
        // The cart belongs to an account: signed-out shoppers sign in first.
        if (!auth.isSignedIn) {
            toast("Sign in to use your cart.")
            auth.requestSignIn()
            return Promise.resolve(false)
        }
        return enqueueCartChange(itemId, computeQuantity)
    }

    const enqueueCartChange = (itemId, computeQuantity) => enqueueCart(async () => {
        const quantity = computeQuantity(cartRef.current[itemId] || 0)
        if (!Number.isInteger(quantity) || quantity < 0) return false
        if (quantity > 99) {
            toast.error("You can order at most 99 of an item.")
            return false
        }
        try {
            await api.setCartItem(itemId, quantity)
            const next = { ...cartRef.current }
            if (quantity === 0) delete next[itemId]
            else next[itemId] = quantity
            applyCart(next)
            return true
        } catch (error) {
            toast.error(`Couldn't update cart: ${error.message}`)
            return false
        }
    })

    const updateCartQuantity = (itemId, quantity) => changeCart(itemId, () => quantity)

    const addToCart = (itemId) => changeCart(itemId, (current) => current + 1)

    // After an order is placed the API has emptied the cart.
    const clearCart = () => enqueueCart(async () => applyCart({}))

    const getCartCount = () => {
        let totalCount = 0;
        for (const items in cartItems) {
            if (cartItems[items] > 0) {
                totalCount += cartItems[items];
            }
        }
        return totalCount;
    }

    // Checkout totals from the products in the list. Items whose product is
    // missing (e.g. removed from the store) have no known price and are left out.
    const getCartTotals = () => {
        let subtotalCents = 0;
        for (const items in cartItems) {
            const itemInfo = products.find((product) => product.id === items);
            if (itemInfo && cartItems[items] > 0) {
                subtotalCents += toCents(itemInfo.offerPrice) * cartItems[items];
            }
        }
        return orderTotals(subtotalCents);
    }

    useEffect(() => {
        fetchProductData()
    }, [])

    // Reload the user and cart whenever who is signed in changes.
    useEffect(() => {
        if (!auth.isLoaded) return
        setUserLoaded(false)
        fetchUserData()
        if (auth.isSignedIn) fetchCart()
        else enqueueCart(async () => applyCart({}))
    }, [auth.isLoaded, auth.sessionKey])

    const value = {
        currency, router,
        isSeller, setIsSeller,
        userData, userLoaded, fetchUserData,
        products, fetchProductData,
        auth,
        cartItems, fetchCart, clearCart,
        addToCart, updateCartQuantity,
        getCartCount, getCartTotals
    }

    return (
        <AppContext.Provider value={value}>
            {props.children}
        </AppContext.Provider>
    )
}
