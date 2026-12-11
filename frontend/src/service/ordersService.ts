import type { Order, OrderStatus } from "../types/orders";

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
        status: "AVAILABLE" as const,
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