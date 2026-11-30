'use client'
import { SignInButton, UserButton } from "@clerk/nextjs";
import Image from "next/image";
import { assets } from "@/assets/assets";
import { useAuthContext } from "@/context/AuthContext";
import { useAppContext } from "@/context/AppContext";

const AccountLabel = ({ label = "Account" }) => (
  <span className="flex items-center gap-2 hover:text-gray-900 transition">
    <Image src={assets.user_icon} alt="user icon" />
    {label}
  </span>
);

// The navbar's account control: Clerk's sign-in/user button, the dev sign-in
// menu, or a plain label when sign-in isn't configured.
const AccountButton = () => {
  const auth = useAuthContext();
  const { userData, router } = useAppContext();

  if (auth.mode === "clerk") {
    return auth.isSignedIn ? (
      <UserButton />
    ) : (
      <SignInButton mode="modal">
        <button><AccountLabel /></button>
      </SignInButton>
    );
  }

  if (auth.mode === "static") {
    return <span><AccountLabel /></span>;
  }

  const go = (path) => { auth.setAccountMenuOpen(false); router.push(path); };

  return (
    <div className="relative">
      <button onClick={() => auth.setAccountMenuOpen(!auth.accountMenuOpen)} aria-haspopup="menu" aria-expanded={auth.accountMenuOpen}>
        <AccountLabel label={auth.isSignedIn && userData ? userData.name : "Account"} />
      </button>
      {auth.accountMenuOpen && (
        <ul role="menu" className="absolute right-0 mt-2 w-56 bg-white border shadow-md z-20 py-1.5 text-sm">
          {auth.isSignedIn ? (
            <>
              <li role="menuitem" className="px-4 py-2 hover:bg-gray-500/10 cursor-pointer" onClick={() => go("/my-orders")}>My Orders</li>
              <li role="menuitem" className="px-4 py-2 hover:bg-gray-500/10 cursor-pointer" onClick={() => go("/cart")}>Cart</li>
              <li role="menuitem" className="px-4 py-2 hover:bg-gray-500/10 cursor-pointer border-t" onClick={auth.signOut}>Sign out</li>
            </>
          ) : (
            <>
              <li className="px-4 py-1.5 text-xs text-gray-500">Development sign-in</li>
              <li role="menuitem" className="px-4 py-2 hover:bg-gray-500/10 cursor-pointer" onClick={() => auth.signInAs("customer")}>Sign in as demo customer</li>
              <li role="menuitem" className="px-4 py-2 hover:bg-gray-500/10 cursor-pointer" onClick={() => auth.signInAs("seller")}>Sign in as demo seller</li>
            </>
          )}
        </ul>
      )}
    </div>
  );
};

export default AccountButton;
