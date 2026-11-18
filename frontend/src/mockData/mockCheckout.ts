import {productsMockData} from "./mockProducts";
import type {CheckoutFormProps} from "../types/checkout";

export const checkoutPropsMock: CheckoutFormProps = {
  cartItems: [
    { product: productsMockData[0], quantity: 1 },
    { product: productsMockData[1], quantity: 2 },
    { product: productsMockData[2], quantity: 1 },
  ],
  savedAddresses: [{id: "1", fullAddress: "123 Rue Principale, Ville, Pays"}],
  taxRate: 0.15,
  onPay: async (payment, order) => { alert("Paiement simulé"); return { approved: true, orderNumber: "ORD123456" }; },
}