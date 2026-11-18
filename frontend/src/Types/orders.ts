import type { CartItem } from "../types/products";
import type { STATUS } from "../constants";

export type OrderStatus = keyof typeof STATUS;

export interface Order {
    id: string;
    status: OrderStatus;
    items: CartItem[];
    total: number;
    amountPaid: number;
    address: string;
    deliveryMode: string;
    refundAmount?: number;
    orderDate: string;
    deliveryNumber?: number;
    deliveryDate?: string;
}

export interface ListHistoryProps {
    orders: Order[];
}

export interface SingleHistoryProps {
    order: Order;
    onClose: () => void;
}