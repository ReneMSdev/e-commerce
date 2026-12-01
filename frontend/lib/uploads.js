// Uploads product images straight from the browser to Cloudinary, using a
// short-lived signature from the API, so image bytes never pass through it.

const PLACEHOLDER_IMAGE =
  "https://raw.githubusercontent.com/avinashdm/gs-images/main/quickcart/k4dafzhwhgcn5tnoylrw.webp";

// For testing against the mock server only: the mock's signature isn't valid
// at Cloudinary, so with NEXT_PUBLIC_FAKE_UPLOADS=true each file "uploads" to
// a placeholder image URL instead.
export const fakeUploads = process.env.NEXT_PUBLIC_FAKE_UPLOADS === "true";

export async function uploadImage(file, signature) {
  if (fakeUploads) return PLACEHOLDER_IMAGE;

  const form = new FormData();
  form.append("file", file);
  form.append("api_key", signature.apiKey);
  form.append("timestamp", String(signature.timestamp));
  form.append("signature", signature.signature);
  form.append("folder", signature.folder);

  const res = await fetch(
    `https://api.cloudinary.com/v1_1/${encodeURIComponent(signature.cloudName)}/image/upload`,
    { method: "POST", body: form }
  );
  const data = await res.json().catch(() => null);
  if (!res.ok) throw new Error(data?.error?.message || `Image upload failed (${res.status})`);
  return data.secure_url;
}
