import type {CartItem, Product} from "../types/products";
import type {OrderItemStatus, STATUS} from "../constants";

export type OrderStatus = keyof typeof STATUS;

export interface Order {
    id: string;
    status: OrderStatus;
    items: OrderItem[];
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

export interface OrderItem {
    product: Product;
    quantity: number;
    status: OrderItemStatus;
}