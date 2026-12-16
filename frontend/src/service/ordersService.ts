import { notifyCartChanged } from "../payment/cartService";
import type { Order, OrderStatus } from "../types/orders";
import type { DeliveryInfo } from "../types/checkout";

interface OrderResponse {
    id: number;
    orderDate: string;
    deliveryDate: string | null;
    status: string;
    trackingNumber: string | null;
    deliveryMode: string;
    deliveryFee: number;
    address: string;
    total: number;
    amountPaid: number;
    refundAmount: number | null;
    items: {
        productId: number;
        name: string;
        unitPrice: number;
        quantity: number;
        isAvailable: boolean;
    }[];
}

const STATUS_FROM_API: Record<string, OrderStatus> = {
    Confirmee: "confirmed",
    EnPreparation: "pending",
    Expediee: "sent",
    Livree: "delivered",
    Annulee: "cancelled",
    AttenteClient: "alert"
};

const STATUS_TO_API: Record<OrderStatus, string> = {
    confirmed: "Confirmee",
    pending: "EnPreparation",
    sent: "Expediee",
    delivered: "Livree",
    cancelled: "Annulee",
    alert: "AttenteClient"
};

const DELIVERY_DELAY: Record<string, string> = {
    Standard: "3 à 5 jours ouvrables",
    Express: "1 à 2 jours ouvrables",
};

const toDate = (value: string) => value.slice(0, 10);

const toOrder = (data: OrderResponse): Order => ({
    id: String(data.id),
    status: STATUS_FROM_API[data.status],
    items: data.items.map((item) => ({
        product: {
            id: item.productId,
            name: item.name,
            description: "",
            price: item.unitPrice,
            quantity: 0,
            image: null,
            category: { id: 0, nom: "" },
            isAvailable: true,
        },
        quantity: item.quantity,
        status: item.isAvailable ? "AVAILABLE" : "UNAVAILABLE",
    })),
    total: data.total,
    amountPaid: data.amountPaid,
    address: data.address,
    deliveryMode: `${data.deliveryMode} (${data.deliveryFee} $, ${DELIVERY_DELAY[data.deliveryMode]})`,
    refundAmount: data.refundAmount ?? undefined,
    orderDate: toDate(data.orderDate),
    deliveryNumber: data.trackingNumber ? Number(data.trackingNumber) : undefined,
    deliveryDate: data.deliveryDate ? toDate(data.deliveryDate) : undefined,
});

export async function FetchOrders(): Promise<Order[]> {
    const response = await fetch("/api/orders", { credentials: "include" });

    if (!response.ok) {
        throw new Error(`Une erreur s'est produite lors du chargement des commandes (${response.status})`);
    }

    const data: OrderResponse[] = await response.json();
    return data.map(toOrder);
}

export async function PlaceOrder(delivery: DeliveryInfo): Promise<string> {
    const response = await fetch("/api/orders/checkout", {
        method: "POST",
        credentials: "include",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({
            address: delivery.address.fullAddress,
            deliveryMode: delivery.mode,
        }),
    });

    if (!response.ok) {
        throw new Error(`Une erreur s'est produite lors du paiement (${response.status})`);
    }

    const data: OrderResponse = await response.json();
    notifyCartChanged();
    return String(data.id);
}

export async function UpdateOrderStatus(
    orderId: string,
    status: OrderStatus
) {
    const response = await fetch(
        `/api/orders/${orderId}/status`,
        {
            method: "PUT",
            credentials: "include",
            headers: {
                "Content-Type": "application/json",
            },
            body: JSON.stringify({
                status: STATUS_TO_API[status],
            }),
        }
    );

    if (!response.ok) {
        const error = await response.text();
        console.error("Erreur backend :", error);
        throw new Error(error);
    }
}