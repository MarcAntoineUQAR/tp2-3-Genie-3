import type { Order } from "../types/orders";
import { productsMockData } from "./mockProducts";
// CECI EST POUR HISTORY
export const ordersMockData: Order[] = [
    {
        id: "1",
        deliveryDate: "2026-11-02",
        status: "delivered",
        items: [
            { product: productsMockData[0], quantity: 3, status: "AVAILABLE" },
            { product: productsMockData[1], quantity: 5, status: "AVAILABLE" },
        ],
        total: 226.42,
        amountPaid: 226.42,
        address: "1203 rue des singes, Lévis, Qc, Canada",
        deliveryMode: "Standard (8 $, 3 à 5 jours ouvrables)",
        orderDate: "2026-11-01",
        deliveryNumber: 3
    },
    {
        id: "2",
        deliveryDate: "2026-11-14",
        status: "pending",
        items: [{ product: productsMockData[2], quantity: 1, status: "AVAILABLE" }],
        total: 417.4,
        amountPaid: 417.4,
        address: "1203 rue des singes, Lévis, Qc, Canada",
        deliveryMode: "Express (15 $, 1 à 2 jours ouvrables)",
        orderDate: "2026-11-01"
    },
    {
        id: "3",
        deliveryDate: "2026-10-20",
        status: "cancelled",
        items: [
            { product: productsMockData[3], quantity: 100, status: "UNAVAILABLE" },
            { product: productsMockData[4], quantity: 1, status: "AVAILABLE" },
        ],
        total: 224.73,
        amountPaid: 224.73,
        address: "1203 rue des singes, Lévis, Qc, Canada",
        deliveryMode: "Standard (8 $, 3 à 5 jours ouvrables)",
        refundAmount: 224.73,
        orderDate: "2026-11-01"
    },
];