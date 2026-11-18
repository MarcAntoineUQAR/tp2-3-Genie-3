export const TAX_RATE = 0.14975;

export const STATUS = {
    delivered: "Livrée",
    pending: "En préparation",
    cancelled: "Annulée",
    confirmed: "Confirmée",
    sent: "Expédiée",
    alert: "Attente du client"
};

export const ORDER_ITEM_STATUS = {
    AVAILABLE: "Disponible",
    UNAVAILABLE: "Indisponible",
    PENDING: "En confirmation",
}

export type OrderItemStatus = keyof typeof ORDER_ITEM_STATUS;