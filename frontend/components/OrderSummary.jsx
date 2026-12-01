import { useAppContext } from "@/context/AppContext";
import { api } from "@/lib/api";
import { formatMoney } from "@/lib/format";
import React, { useEffect, useState } from "react";
import toast from "react-hot-toast";

const OrderSummary = () => {

  const { auth, currency, router, getCartCount, getCartTotals, clearCart, fetchCart } = useAppContext()
  const totals = getCartTotals()
  const [selectedAddress, setSelectedAddress] = useState(null);
  const [isDropdownOpen, setIsDropdownOpen] = useState(false);

  const [userAddresses, setUserAddresses] = useState([]);
  const [placing, setPlacing] = useState(false);

  const fetchUserAddresses = async () => {
    try {
      setUserAddresses(await api.listAddresses());
    } catch (error) {
      toast.error(`Couldn't load addresses: ${error.message}`);
    }
  }

  const handleAddressSelect = (address) => {
    setSelectedAddress(address);
    setIsDropdownOpen(false);
  };

  // The API builds the order from the saved cart with its own prices; the
  // totals shown here are for display only.
  const createOrder = async () => {
    if (!auth.isSignedIn) {
      auth.requestSignIn();
      return;
    }
    if (!selectedAddress) {
      toast.error("Please select an address.");
      return;
    }
    if (getCartCount() === 0) {
      toast.error("Your cart is empty.");
      return;
    }
    setPlacing(true);
    try {
      await api.placeOrder(selectedAddress.id);
      await clearCart(); // the API empties the cart when the order is placed
      router.push("/order-placed");
    } catch (error) {
      toast.error(`Couldn't place order: ${error.message}`);
      // The server's cart may differ from what's shown (e.g. emptied in another tab).
      fetchCart();
    } finally {
      setPlacing(false);
    }
  }

  useEffect(() => {
    if (!auth.isLoaded) return;
    setSelectedAddress(null);
    if (auth.isSignedIn) fetchUserAddresses();
    else setUserAddresses([]);
  }, [auth.isLoaded, auth.sessionKey])

  return (
    <div className="w-full md:w-96 bg-gray-500/5 p-5">
      <h2 className="text-xl md:text-2xl font-medium text-gray-700">
        Order Summary
      </h2>
      <hr className="border-gray-500/30 my-5" />
      <div className="space-y-6">
        <div>
          <label className="text-base font-medium uppercase text-gray-600 block mb-2">
            Select Address
          </label>
          <div className="relative inline-block w-full text-sm border">
            <button
              className="peer w-full text-left px-4 pr-2 py-2 bg-white text-gray-700 focus:outline-none"
              onClick={() => setIsDropdownOpen(!isDropdownOpen)}
            >
              <span>
                {selectedAddress
                  ? `${selectedAddress.fullName}, ${selectedAddress.area}, ${selectedAddress.city}, ${selectedAddress.state}`
                  : "Select Address"}
              </span>
              <svg className={`w-5 h-5 inline float-right transition-transform duration-200 ${isDropdownOpen ? "rotate-0" : "-rotate-90"}`}
                xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24" stroke="#6B7280"
              >
                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M19 9l-7 7-7-7" />
              </svg>
            </button>

            {isDropdownOpen && (
              <ul className="absolute w-full bg-white border shadow-md mt-1 z-10 py-1.5">
                {userAddresses.map((address) => (
                  <li
                    key={address.id}
                    className="px-4 py-2 hover:bg-gray-500/10 cursor-pointer"
                    onClick={() => handleAddressSelect(address)}
                  >
                    {address.fullName}, {address.area}, {address.city}, {address.state}
                  </li>
                ))}
                <li
                  onClick={() => router.push("/add-address")}
                  className="px-4 py-2 hover:bg-gray-500/10 cursor-pointer text-center"
                >
                  + Add New Address
                </li>
              </ul>
            )}
          </div>
        </div>

        <div>
          <label className="text-base font-medium uppercase text-gray-600 block mb-2">
            Promo Code
          </label>
          <div className="flex flex-col items-start gap-3">
            <input
              type="text"
              placeholder="Enter promo code"
              className="flex-grow w-full outline-none p-2.5 text-gray-600 border"
            />
            <button className="bg-orange-600 text-white px-9 py-2 hover:bg-orange-700">
              Apply
            </button>
          </div>
        </div>

        <hr className="border-gray-500/30 my-5" />

        <div className="space-y-4">
          <div className="flex justify-between text-base font-medium">
            <p className="uppercase text-gray-600">Items {getCartCount()}</p>
            <p className="text-gray-800">{currency}{formatMoney(totals.subtotal)}</p>
          </div>
          <div className="flex justify-between">
            <p className="text-gray-600">Shipping Fee</p>
            <p className="font-medium text-gray-800">Free</p>
          </div>
          <div className="flex justify-between">
            <p className="text-gray-600">Tax (2%)</p>
            <p className="font-medium text-gray-800">{currency}{formatMoney(totals.tax)}</p>
          </div>
          <div className="flex justify-between text-lg md:text-xl font-medium border-t pt-3">
            <p>Total</p>
            <p>{currency}{formatMoney(totals.total)}</p>
          </div>
        </div>
      </div>

      <button onClick={createOrder} disabled={placing} className="w-full bg-orange-600 text-white py-3 mt-5 hover:bg-orange-700 disabled:opacity-60">
        {placing ? "Placing order..." : "Place Order"}
      </button>
    </div>
  );
};

export default OrderSummary;