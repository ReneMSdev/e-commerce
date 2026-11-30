// The only module that talks to the backend. Every call here maps to one
// operation in api-spec/openapi.yaml; pages and components don't call fetch.

// Falls back to the local mock server in development only, so a production
// build without NEXT_PUBLIC_API_URL fails loudly instead of calling the mock.
const BASE_URL =
  process.env.NEXT_PUBLIC_API_URL ||
  (process.env.NODE_ENV === "production" ? "" : "http://localhost:4010");

// Until Clerk is added (Phase 4), protected calls send a placeholder token from
// NEXT_PUBLIC_DEV_TOKEN, which the mock server accepts. Phase 4 replaces this
// with setTokenProvider(() => clerk.session.getToken()).
let tokenProvider = async () => process.env.NEXT_PUBLIC_DEV_TOKEN || null;

export function setTokenProvider(provider) {
  tokenProvider = provider;
}

export class ApiError extends Error {
  constructor(status, problem) {
    super(problem?.detail || problem?.title || `Request failed (${status})`);
    this.name = "ApiError";
    this.status = status;
    this.problem = problem; // RFC 9457 problem details, when the API sent one
  }
}

async function request(method, path, { body, auth = true } = {}) {
  if (!BASE_URL) throw new Error("The API URL isn't configured (NEXT_PUBLIC_API_URL).");
  const headers = { Accept: "application/json" };
  if (body !== undefined) headers["Content-Type"] = "application/json";
  if (auth) {
    const token = await tokenProvider();
    if (token) headers.Authorization = `Bearer ${token}`;
  }

  const res = await fetch(`${BASE_URL}${path}`, {
    method,
    headers,
    body: body === undefined ? undefined : JSON.stringify(body),
  });

  const text = await res.text();
  let data = null;
  try {
    data = text ? JSON.parse(text) : null;
  } catch {
    // Not JSON (e.g. an HTML error page from a proxy).
    if (res.ok) throw new ApiError(res.status, { title: "The API returned an unexpected response." });
  }
  if (!res.ok) throw new ApiError(res.status, data);
  return data;
}

const id = (value) => encodeURIComponent(value);

export const api = {
  // Products (public)
  listProducts: ({ category } = {}) =>
    request("GET", `/api/products${category ? `?category=${id(category)}` : ""}`, { auth: false }),
  getProduct: (productId) => request("GET", `/api/products/${id(productId)}`, { auth: false }),

  // Account
  getMe: () => request("GET", "/api/me"),

  // Cart
  getCart: () => request("GET", "/api/cart"),
  setCartItem: (productId, quantity) =>
    request("PUT", `/api/cart/items/${id(productId)}`, { body: { quantity } }),

  // Addresses
  listAddresses: () => request("GET", "/api/addresses"),
  createAddress: (address) => request("POST", "/api/addresses", { body: address }),

  // Orders
  listMyOrders: () => request("GET", "/api/orders"),
  placeOrder: (addressId) => request("POST", "/api/orders", { body: { addressId } }),

  // Seller
  listSellerProducts: () => request("GET", "/api/seller/products"),
  createProduct: (product) => request("POST", "/api/seller/products", { body: product }),
  listSellerOrders: () => request("GET", "/api/seller/orders"),
  createUploadSignature: () => request("POST", "/api/seller/uploads/signature"),

  // Development sign-in on the .NET API (Development environment only; not
  // part of the spec and absent from the mock server).
  devToken: (role) => request("POST", "/api/dev/token", { body: { role }, auth: false }),
};
