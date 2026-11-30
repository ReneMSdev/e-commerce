'use client'
import Navbar from '@/components/seller/Navbar'
import Sidebar from '@/components/seller/Sidebar'
import React from 'react'
import { useAppContext } from '@/context/AppContext'
import Loading from '@/components/Loading'

const Layout = ({ children }) => {
  const { auth, isSeller, userLoaded, router } = useAppContext()

  // Wait until we know who is signed in and, if signed in, their role.
  if (!auth.isLoaded || !userLoaded) return <Loading />

  if (!isSeller) {
    return (
      <div className='h-screen flex flex-col items-center justify-center gap-4 text-gray-600'>
        <p className='text-xl'>The seller dashboard is for seller accounts.</p>
        {auth.isSignedIn ? (
          <button onClick={() => router.push('/')} className='px-8 py-2 border rounded hover:bg-slate-50'>Back to the store</button>
        ) : (
          <button onClick={auth.requestSignIn} className='px-8 py-2 bg-orange-600 text-white rounded hover:bg-orange-700'>Sign in</button>
        )}
      </div>
    )
  }

  return (
    <div>
      <Navbar />
      <div className='flex w-full'>
        <Sidebar />
        {children}
      </div>
    </div>
  )
}

export default Layout