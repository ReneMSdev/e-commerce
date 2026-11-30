'use client';
import React, { useEffect, useState } from "react";
import { assets } from "@/assets/assets";
import { api } from "@/lib/api";
import { formatMoney, paymentMethodLabel, paymentStatusLabel } from "@/lib/format";
import toast from "react-hot-toast";
import Image from "next/image";
import { useAppContext } from "@/context/AppContext";
import Footer from "@/components/Footer";
import Navbar from "@/components/Navbar";
import Loading from "@/components/Loading";

const MyOrders = () => {

    const { auth, currency } = useAppContext();

    const [orders, setOrders] = useState([]);
    const [loading, setLoading] = useState(true);

    const fetchOrders = async () => {
        try {
            setOrders(await api.listMyOrders())
        } catch (error) {
            toast.error(`Couldn't load orders: ${error.message}`)
        } finally {
            setLoading(false);
        }
    }

    useEffect(() => {
        if (!auth.isLoaded) return;
        if (auth.isSignedIn) {
            setLoading(true);
            fetchOrders();
        } else {
            setOrders([]);
            setLoading(false);
        }
    }, [auth.isLoaded, auth.sessionKey]);

    return (
        <>
            <Navbar />
            <div className="flex flex-col justify-between px-6 md:px-16 lg:px-32 py-6 min-h-screen">
                <div className="space-y-5">
                    <h2 className="text-lg font-medium mt-6">My Orders</h2>
                    {!auth.isSignedIn && auth.isLoaded ? (
                        <div className="flex flex-col items-start gap-3 text-gray-600">
                            <p>Sign in to see your orders.</p>
                            <button onClick={auth.requestSignIn} className="px-8 py-2 bg-orange-600 text-white rounded hover:bg-orange-700">Sign in</button>
                        </div>
                    ) : loading ? <Loading /> : (<div className="max-w-5xl border-t border-gray-300 text-sm">
                        {orders.map((order) => (
                            <div key={order.id} className="flex flex-col md:flex-row gap-5 justify-between p-5 border-b border-gray-300">
                                <div className="flex-1 flex gap-5 max-w-80">
                                    <Image
                                        className="max-w-16 max-h-16 object-cover"
                                        src={assets.box_icon}
                                        alt="box_icon"
                                    />
                                    <p className="flex flex-col gap-3">
                                        <span className="font-medium text-base">
                                            {order.items.map((item) => item.name + ` x ${item.quantity}`).join(", ")}
                                        </span>
                                        <span>Items : {order.items.length}</span>
                                    </p>
                                </div>
                                <div>
                                    <p>
                                        <span className="font-medium">{order.address.fullName}</span>
                                        <br />
                                        <span >{order.address.area}</span>
                                        <br />
                                        <span>{`${order.address.city}, ${order.address.state}`}</span>
                                        <br />
                                        <span>{order.address.phoneNumber}</span>
                                    </p>
                                </div>
                                <p className="font-medium my-auto">{currency}{formatMoney(order.amount)}</p>
                                <div>
                                    <p className="flex flex-col">
                                        <span>Method : {paymentMethodLabel(order.paymentMethod)}</span>
                                        <span>Date : {new Date(order.createdAt).toLocaleDateString()}</span>
                                        <span>Payment : {paymentStatusLabel(order.paymentStatus)}</span>
                                    </p>
                                </div>
                            </div>
                        ))}
                    </div>)}
                </div>
            </div>
            <Footer />
        </>
    );
};

export default MyOrders;