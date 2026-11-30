'use client'
import { ClerkProvider, useAuth, useClerk } from "@clerk/nextjs";
import { createContext, useContext, useEffect, useState } from "react";
import toast from "react-hot-toast";
import { api, setTokenProvider } from "@/lib/api";

// Which sign-in is active, decided at build time from env vars:
// - "clerk":  NEXT_PUBLIC_CLERK_PUBLISHABLE_KEY is set (real sign-in).
// - "dev":    NEXT_PUBLIC_DEV_AUTH=true; sign in as a demo customer or seller
//             with tokens from the .NET API's development-only endpoint.
// - "static": neither; sends NEXT_PUBLIC_DEV_TOKEN if set (mock server only).
const clerkKey = process.env.NEXT_PUBLIC_CLERK_PUBLISHABLE_KEY;
export const authMode = clerkKey ? "clerk" : process.env.NEXT_PUBLIC_DEV_AUTH === "true" ? "dev" : "static";

const DEV_TOKEN_KEY = "quickcart.devToken";

const AuthContext = createContext(null);

// { mode, isLoaded, isSignedIn, sessionKey, requestSignIn(), signOut(),
//   accountMenuOpen, setAccountMenuOpen, signInAs(role) (dev mode only) }
// sessionKey changes whenever the signed-in user changes, so data can reload.
export const useAuthContext = () => useContext(AuthContext);

function ClerkAuth({ children }) {
  const { isLoaded, isSignedIn, userId, getToken, signOut } = useAuth();
  const clerk = useClerk();
  const [accountMenuOpen, setAccountMenuOpen] = useState(false);

  // Set during render (idempotent) so child effects already use it on their first run.
  setTokenProvider(async () => (await getToken()) ?? null);

  const value = {
    mode: "clerk",
    isLoaded,
    isSignedIn: !!isSignedIn,
    sessionKey: isSignedIn ? userId : "signed-out",
    requestSignIn: () => clerk.openSignIn(),
    signOut: () => signOut(),
    accountMenuOpen,
    setAccountMenuOpen,
  };
  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

function DevAuth({ children }) {
  const [token, setToken] = useState(null);
  const [isLoaded, setIsLoaded] = useState(false);
  const [accountMenuOpen, setAccountMenuOpen] = useState(false);

  useEffect(() => {
    try {
      setToken(localStorage.getItem(DEV_TOKEN_KEY));
    } catch {
      // Storage unavailable (private window): start signed out.
    }
    setIsLoaded(true);
  }, []);

  setTokenProvider(async () => token);

  const signInAs = async (role) => {
    try {
      const { token: issued } = await api.devToken(role);
      try { localStorage.setItem(DEV_TOKEN_KEY, issued); } catch { /* keep it in memory only */ }
      setToken(issued);
      setAccountMenuOpen(false);
    } catch (error) {
      toast.error(`Dev sign-in failed: ${error.message}`);
    }
  };

  const signOut = () => {
    try { localStorage.removeItem(DEV_TOKEN_KEY); } catch { /* nothing stored */ }
    setToken(null);
    setAccountMenuOpen(false);
  };

  const value = {
    mode: "dev",
    isLoaded,
    isSignedIn: !!token,
    sessionKey: token ?? "signed-out",
    requestSignIn: () => setAccountMenuOpen(true),
    signOut,
    signInAs,
    accountMenuOpen,
    setAccountMenuOpen,
  };
  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

function StaticAuth({ children }) {
  const token = process.env.NEXT_PUBLIC_DEV_TOKEN || null;
  const [accountMenuOpen, setAccountMenuOpen] = useState(false);
  setTokenProvider(async () => token);

  const value = {
    mode: "static",
    isLoaded: true,
    isSignedIn: !!token,
    sessionKey: token ? "static" : "signed-out",
    requestSignIn: () => toast.error("Sign-in isn't configured (set NEXT_PUBLIC_CLERK_PUBLISHABLE_KEY or NEXT_PUBLIC_DEV_AUTH)."),
    signOut: () => {},
    accountMenuOpen,
    setAccountMenuOpen,
  };
  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function AuthProvider({ children }) {
  if (authMode === "clerk") {
    return (
      <ClerkProvider publishableKey={clerkKey}>
        <ClerkAuth>{children}</ClerkAuth>
      </ClerkProvider>
    );
  }
  if (authMode === "dev") return <DevAuth>{children}</DevAuth>;
  return <StaticAuth>{children}</StaticAuth>;
}
