// Display labels for API enum values (api-spec/openapi.yaml, Order schema).

const PAYMENT_METHODS = { cod: "COD" };
const PAYMENT_STATUSES = { pending: "Pending", paid: "Paid" };

export const paymentMethodLabel = (value) => PAYMENT_METHODS[value] ?? value;
export const paymentStatusLabel = (value) => PAYMENT_STATUSES[value] ?? value;
