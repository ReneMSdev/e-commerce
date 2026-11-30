'use client'
import { api } from "@/lib/api";
import { useRouter } from "next/navigation";
import { createContext, useContext, useEffect, useState } from "react";
import toast from "react-hot-toast";

export const AppContext = createContext();

export const useAppContext = () => {
    return useContext(AppContext)
}

export const AppContextProvider = (props) => {

    const currency = process.env.NEXT_PUBLIC_CURRENCY
    const router = useRouter()

    const [products, setProducts] = useState([])
    const [userData, setUserData] = useState(null)
    const [isSeller, setIsSeller] = useState(false)
    // Cart as { [productId]: quantity }, loaded from and saved to the API.
    const [cartItems, setCartItems] = useState({})

    const fetchProductData = async () => {
        try {
            setProducts(await api.listProducts())
        } catch (error) {
            toast.error(`Couldn't load products: ${error.message}`)
        }
    }

    const fetchUserData = async () => {
        try {
            const me = await api.getMe()
            setUserData(me)
            setIsSeller(me.isSeller)
        } catch {
            // Not signed in (or the API is down): browse as a guest.
            setUserData(null)
            setIsSeller(false)
        }
    }

    const fetchCart = async () => {
        try {
            const cart = await api.getCart()
            setCartItems(Object.fromEntries(cart.items.map((item) => [item.productId, item.quantity])))
        } catch {
            setCartItems({})
        }
    }

    // The API sets (not adds) a quantity, so once a call succeeds the cart
    // holds exactly the quantity sent; apply it locally.
    const saveCartQuantity = async (itemId, quantity) => {
        try {
            await api.setCartItem(itemId, quantity)
            setCartItems((current) => {
                const next = { ...current }
                if (quantity === 0) delete next[itemId]
                else next[itemId] = quantity
                return next
            })
        } catch (error) {
            toast.error(`Couldn't update cart: ${error.message}`)
        }
    }

    const updateCartQuantity = async (itemId, quantity) => {
        if (!Number.isInteger(quantity) || quantity < 0) return
        if (quantity > 99) {
            toast.error("You can order at most 99 of an item.")
            return
        }
        await saveCartQuantity(itemId, quantity)
    }

    const addToCart = async (itemId) => {
        await updateCartQuantity(itemId, (cartItems[itemId] || 0) + 1)
    }

    const getCartCount = () => {
        let totalCount = 0;
        for (const items in cartItems) {
            if (cartItems[items] > 0) {
                totalCount += cartItems[items];
            }
        }
        return totalCount;
    }

    const getCartAmount = () => {
        let totalAmount = 0;
        for (const items in cartItems) {
            const itemInfo = products.find((product) => product.id === items);
            // Skip items whose product isn't in the list (e.g. since removed).
            if (itemInfo && cartItems[items] > 0) {
                totalAmount += itemInfo.offerPrice * cartItems[items];
            }
        }
        return Math.floor(totalAmount * 100) / 100;
    }

    useEffect(() => {
        fetchProductData()
        fetchUserData()
        fetchCart()
    }, [])

    const value = {
        currency, router,
        isSeller, setIsSeller,
        userData, fetchUserData,
        products, fetchProductData,
        cartItems, setCartItems, fetchCart,
        addToCart, updateCartQuantity,
        getCartCount, getCartAmount
    }

    return (
        <AppContext.Provider value={value}>
            {props.children}
        </AppContext.Provider>
    )
}
