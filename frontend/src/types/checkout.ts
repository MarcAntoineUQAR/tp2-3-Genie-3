import type { Product } from "./products";

export interface Address {
  id: string;
  fullAddress: string;
}

export type DeliveryModeId = "standard" | "express";

export const DELIVERY_MODES: Record<DeliveryModeId, { label: string; price: number; delay: string }> = {
  standard: {
    label: "Livraison standard",
    price: 8,
    delay: "3 à 5 jours ouvrables",
  },
  express: {
    label: "Livraison express",
    price: 15,
    delay: "1 à 2 jours ouvrables",
  },
};

export interface DeliveryInfo {
  address: Address;
  mode: DeliveryModeId;
}

export interface CartItem {
  product: Product;
  quantity: number;
}

export interface OrderTotals {
  subtotal: number;
  taxes: number;
  deliveryFee: number;
  total: number;
}

export interface OrderDetails {
  items: CartItem[];
  delivery: DeliveryInfo;
  totals: OrderTotals;
}

export type CardType = "debit" | "credit";

export interface PaymentInfo {
  cardType: CardType;
  holderName: string;
  cardNumber: string;
  expiry: string;
  cvv: string;
}

export type PaymentResult =
  | { approved: true; orderNumber: string }
  | { approved: false };


export interface CheckoutFormProps {
  cartItems: CartItem[];
  savedAddresses: Address[];
  taxRate: number;
  onPay: (payment: PaymentInfo, order: OrderDetails) => Promise<PaymentResult>;
}

export interface DeliverySectionProps {
  savedAddresses: Address[];
  value: DeliveryInfo | null;
  onComplete: (delivery: DeliveryInfo) => void;
}

export interface SummarySectionProps {
  items: CartItem[];
  delivery: DeliveryInfo;
  totals: OrderTotals;
  onQuantityChange: (productId: CartItem["product"]["id"], quantity: number) => void;
  onRemove: (productId: CartItem["product"]["id"]) => void;
  onComplete: () => void;
}

export interface PaymentSectionProps {
  total: number;
  onPay: (payment: PaymentInfo) => Promise<PaymentResult>;
  onApproved: (orderNumber: string) => void;
}

export interface ConfirmationSectionProps {
  orderNumber: string;
  amountPaid: number;
  delivery: DeliveryInfo;
}
