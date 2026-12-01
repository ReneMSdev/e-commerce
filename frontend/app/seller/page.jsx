'use client'
import React, { useState } from "react";
import { assets } from "@/assets/assets";
import Image from "next/image";
import { api } from "@/lib/api";
import { fakeUploads, uploadImage } from "@/lib/uploads";
import toast from "react-hot-toast";

const AddProduct = () => {

  const [files, setFiles] = useState([]);
  const [name, setName] = useState('');
  const [description, setDescription] = useState('');
  const [category, setCategory] = useState('Earphone');
  const [price, setPrice] = useState('');
  const [offerPrice, setOfferPrice] = useState('');
  const [saving, setSaving] = useState(false);
  const [formKey, setFormKey] = useState(0); // remounts the form to clear file inputs

  const resetForm = () => {
    setFormKey((key) => key + 1);
    setFiles([]);
    setName('');
    setDescription('');
    setCategory('Earphone');
    setPrice('');
    setOfferPrice('');
  };

  const handleSubmit = async (e) => {
    e.preventDefault();

    const images = files.filter(Boolean);
    if (images.length === 0) {
      toast.error("Add at least one product image.");
      return;
    }
    if (Number(offerPrice) > Number(price)) {
      toast.error("Offer price can't be higher than the price.");
      return;
    }

    setSaving(true);
    try {
      // Upload straight to Cloudinary, then save the product with the URLs.
      // Fake-upload mode (testing without Cloudinary) needs no signature.
      const signature = fakeUploads ? null : await api.createUploadSignature();
      const imageUrls = await Promise.all(images.map((file) => uploadImage(file, signature)));
      await api.createProduct({
        name: name.trim(),
        description: description.trim(),
        category,
        price: Number(price),
        offerPrice: Number(offerPrice),
        images: imageUrls,
      });
      toast.success("Product added");
      resetForm();
    } catch (error) {
      toast.error(`Couldn't add product: ${error.message}`);
    } finally {
      setSaving(false);
    }
  };

  return (
    <div className="flex-1 min-h-screen flex flex-col justify-between">
      <form key={formKey} onSubmit={handleSubmit} className="md:p-10 p-4 space-y-5 max-w-lg">
        <div>
          <p className="text-base font-medium">Product Image</p>
          <div className="flex flex-wrap items-center gap-3 mt-2">

            {[...Array(4)].map((_, index) => (
              <label key={index} htmlFor={`image${index}`}>
                <input onChange={(e) => {
                  const updatedFiles = [...files];
                  updatedFiles[index] = e.target.files[0];
                  setFiles(updatedFiles);
                }} type="file" accept="image/*" id={`image${index}`} hidden />
                <Image
                  key={index}
                  className="max-w-24 cursor-pointer"
                  src={files[index] ? URL.createObjectURL(files[index]) : assets.upload_area}
                  alt=""
                  width={100}
                  height={100}
                />
              </label>
            ))}

          </div>
        </div>
        <div className="flex flex-col gap-1 max-w-md">
          <label className="text-base font-medium" htmlFor="product-name">
            Product Name
          </label>
          <input
            id="product-name"
            type="text"
            placeholder="Type here"
            className="outline-none md:py-2.5 py-2 px-3 rounded border border-gray-500/40"
            onChange={(e) => setName(e.target.value)}
            value={name}
            required
          />
        </div>
        <div className="flex flex-col gap-1 max-w-md">
          <label
            className="text-base font-medium"
            htmlFor="product-description"
          >
            Product Description
          </label>
          <textarea
            id="product-description"
            rows={4}
            className="outline-none md:py-2.5 py-2 px-3 rounded border border-gray-500/40 resize-none"
            placeholder="Type here"
            onChange={(e) => setDescription(e.target.value)}
            value={description}
            required
          ></textarea>
        </div>
        <div className="flex items-center gap-5 flex-wrap">
          <div className="flex flex-col gap-1 w-32">
            <label className="text-base font-medium" htmlFor="category">
              Category
            </label>
            <select
              id="category"
              className="outline-none md:py-2.5 py-2 px-3 rounded border border-gray-500/40"
              onChange={(e) => setCategory(e.target.value)}
              value={category}
            >
              <option value="Earphone">Earphone</option>
              <option value="Headphone">Headphone</option>
              <option value="Watch">Watch</option>
              <option value="Smartphone">Smartphone</option>
              <option value="Laptop">Laptop</option>
              <option value="Camera">Camera</option>
              <option value="Accessories">Accessories</option>
            </select>
          </div>
          <div className="flex flex-col gap-1 w-32">
            <label className="text-base font-medium" htmlFor="product-price">
              Product Price
            </label>
            <input
              id="product-price"
              type="number"
              placeholder="0"
              className="outline-none md:py-2.5 py-2 px-3 rounded border border-gray-500/40"
              onChange={(e) => setPrice(e.target.value)}
              value={price}
              min="0"
              step="0.01"
              required
            />
          </div>
          <div className="flex flex-col gap-1 w-32">
            <label className="text-base font-medium" htmlFor="offer-price">
              Offer Price
            </label>
            <input
              id="offer-price"
              type="number"
              placeholder="0"
              className="outline-none md:py-2.5 py-2 px-3 rounded border border-gray-500/40"
              onChange={(e) => setOfferPrice(e.target.value)}
              value={offerPrice}
              min="0"
              step="0.01"
              required
            />
          </div>
        </div>
        <button type="submit" disabled={saving} className="px-8 py-2.5 bg-orange-600 text-white font-medium rounded disabled:opacity-60">
          {saving ? "ADDING..." : "ADD"}
        </button>
      </form>
      {/* <Footer /> */}
    </div>
  );
};

export default AddProduct;