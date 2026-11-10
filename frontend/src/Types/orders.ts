import type { CartItem } from "./products";
import type { STATUS } from "../constants";

export type OrderStatus = keyof typeof STATUS;

export interface Order {
    id: string;
    deliveryDate: string;
    status: OrderStatus;
    items: CartItem[];
    total: number;
    amountPaid: number;
    address: string;
    deliveryMode: string;
    refundAmount?: number;
}

export interface ListHistoryProps {
    orders: Order[];
}

export interface SingleHistoryProps {
    order: Order;
    onClose: () => void;
}