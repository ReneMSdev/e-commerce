# Cloudinary setup

Product images upload straight from the seller's browser to Cloudinary; the
API only signs the upload (its secret never leaves the server). Until this is
set up, `POST /api/seller/uploads/signature` returns 503, and local testing
uses `NEXT_PUBLIC_FAKE_UPLOADS=true` (a placeholder image URL, no upload).

## 1. Account

Sign up at cloudinary.com (the free plan is enough). From the dashboard note
the **cloud name**, **API key** and **API secret**.

## 2. Configure the API

Environment variables (or user secrets locally; Key Vault on Azure). Never
commit the secret.

```
Cloudinary__CloudName=your-cloud-name
Cloudinary__ApiKey=123456789012345
Cloudinary__ApiSecret=...
```

Optional: `Cloudinary__Folder` (default `quickcart/products`).

`Products:AllowedImageHosts` already includes `res.cloudinary.com`, which is
where uploaded images are served from. (Development also allows
`raw.githubusercontent.com`, used by the starter catalog and fake uploads.)

## 3. Configure the frontend

Remove `NEXT_PUBLIC_FAKE_UPLOADS` (or set it to anything but `true`) and
rebuild. `next.config.mjs` already allows `res.cloudinary.com` images.

## 4. Check it

Sign in as a seller, add a product with an image: the browser calls the
signature endpoint, then `api.cloudinary.com/v1_1/<cloud>/image/upload`, and
the product's image URL starts with `https://res.cloudinary.com/<cloud>/`.
