// Display labels for API enum values (api-spec/openapi.yaml, Order schema).

const PAYMENT_METHODS = { cod: "COD" };
const PAYMENT_STATUSES = { pending: "Pending", paid: "Paid" };

export const paymentMethodLabel = (value) => PAYMENT_METHODS[value] ?? value;
export const paymentStatusLabel = (value) => PAYMENT_STATUSES[value] ?? value;

// Money is handled in whole cents to avoid floating-point drift.
export const toCents = (amount) => Math.round(amount * 100);
export const formatMoney = (amount) => Number(amount).toFixed(2);

// Same rule as the API (Order schema): tax is 2% of the subtotal, rounded
// down to a whole currency unit; shipping is free.
export const orderTotals = (subtotalCents) => {
  const taxCents = Math.floor((subtotalCents * 2) / 10000) * 100;
  return {
    subtotal: subtotalCents / 100,
    tax: taxCents / 100,
    total: (subtotalCents + taxCents) / 100,
  };
};
