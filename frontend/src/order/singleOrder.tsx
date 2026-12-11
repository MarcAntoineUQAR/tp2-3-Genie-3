import type {OrderStatus, SingleHistoryProps} from "../types/orders";
import { STATUS } from "../constants";
import "../styles/products.css";
import "../styles/history.css";
import { useState } from "react";
import { UpdateOrderStatus } from "@/service/ordersService";

const money = (amount: number) => `${amount.toFixed(2)} $`;

function SingleOrder({ order, onClose }: SingleHistoryProps) {
    const [isEditingStatus, setIsEditingStatus] = useState(false);
    const [selectedStatus, setSelectedStatus] = useState<OrderStatus>(order.status);

    return (
        <div className="history-overlay" onClick={onClose}>
            <div
                className={`history-modal ${
                    isEditingStatus ? "history-modal-expanded" : ""
                }`}
                onClick={(e) => e.stopPropagation()}
            >
                <div className="history-modal-content">
                    <div className="history-modal-left">
                        <h2 className="history-modal-title">
                            Commande #{order.id}
                        </h2>

                        <section className="history-section">
                            <p className="history-row">
                                <span>Date de la commande</span>
                                <span>{order.orderDate}</span>
                            </p>

                            <p className="history-row">
                                <span>Prix total</span>
                                <span>{money(order.total)}</span>
                            </p>

                            <p className="history-row">
                                <span>Adresse</span>
                                <span>{order.address}</span>
                            </p>

                            <p className="history-row">
                                <span>Statut</span>
                                <span>{STATUS[order.status]}</span>
                            </p>
                        </section>

                        {(order.status === "sent" ||
                            order.status === "delivered") && (
                            <section className="history-section">
                                <p className="history-row">
                                    <span>Numéro de suivi de livraison</span>
                                    <span>{order.deliveryNumber}</span>
                                </p>

                                <p className="history-row">
                                    <span>Date de livraison</span>
                                    <span>{order.deliveryDate}</span>
                                </p>

                                <p className="history-row">
                                    <span>Mode de livraison</span>
                                    <span>{order.deliveryMode}</span>
                                </p>
                            </section>
                        )}

                        <div className="history-actions">
                            <button
                                className="add-to-cart-button"
                                type="button"
                                onClick={onClose}
                            >
                                Fermer
                            </button>

                            {order.status === "pending" && (
                                <button
                                    className="add-to-cart-button"
                                    type="button"
                                    onClick={() => setIsEditingStatus(true)}
                                >
                                    Modifier statut
                                </button>
                            )}
                        </div>
                    </div>

                    {isEditingStatus && (
                        <div className="history-modal-right">
                            <h3>Modifier le statut</h3>

                            <label className="status-option">
                                <input
                                    type="radio"
                                    checked={selectedStatus === "confirmed"}
                                    onChange={() =>
                                        setSelectedStatus("confirmed")
                                    }
                                />
                                Confirmée
                            </label>

                            <label className="status-option">
                                <input
                                    type="radio"
                                    checked={selectedStatus === "pending"}
                                    onChange={() =>
                                        setSelectedStatus("pending")
                                    }
                                />
                                En préparation
                            </label>

                            <label className="status-option">
                                <input
                                    type="radio"
                                    checked={selectedStatus === "sent"}
                                    onChange={() =>
                                        setSelectedStatus("sent")
                                    }
                                />
                                Expédiée
                            </label>

                            <label className="status-option">
                                <input
                                    type="radio"
                                    checked={selectedStatus === "delivered"}
                                    onChange={() =>
                                        setSelectedStatus("delivered")
                                    }
                                />
                                Livrée
                            </label>

                            <button
                                className="add-to-cart-button"
                                type="button"
                                onClick={async () => {
                                    try {
                                        await UpdateOrderStatus(
                                            order.id,
                                            selectedStatus
                                        );

                                        window.location.reload();
                                    } catch (error) {
                                        console.error(error);
                                    }
                                }}
                            >
                                Sauvegarder
                            </button>
                        </div>
                    )}
                </div>
            </div>
        </div>
    );
}

export default SingleOrder;