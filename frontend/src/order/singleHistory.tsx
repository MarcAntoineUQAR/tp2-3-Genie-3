import type { SingleHistoryProps } from "../types/orders";
import { STATUS } from "../constants";
import "../styles/products.css";
import "../styles/history.css";
import {useState} from "react";

const money = (amount: number) => `${amount.toFixed(2)} $`;

function SingleHistory({ order, onClose }: SingleHistoryProps) {
    return (
        <div className="history-overlay" onClick={onClose}>
            <div className="history-modal" onClick={(e) => e.stopPropagation()}>
                <h2 className="history-modal-title">Commande #{order.id}</h2>

                <section className="history-section">
                    {order.items.map(({ product, quantity }) => (
                        <p key={product.id} className="history-row">
                            <span>{quantity} × {product.name}</span>
                            <span>{money(product.price)} / unité</span>
                        </p>
                    ))}
                </section>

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
                        <span>Montant payé</span>
                        <span>{money(order.amountPaid)}</span>
                    </p>
                    <p className="history-row">
                        <span>Adresse</span>
                        <span>{order.address}</span>
                    </p>
                    <p className="history-row">
                        <span>Mode de livraison</span>
                        <span>{order.deliveryMode}</span>
                    </p>
                    <p className="history-row">
                        <span>Statut</span>
                        <span>{STATUS[order.status]}</span>
                    </p>
                    {order.status === "cancelled" && order.refundAmount !== undefined && (
                        <p className="history-row history-refund">
                            <span>Montant remboursé</span>
                            <span>{money(order.refundAmount)}</span>
                        </p>
                    )}
                </section>
                {order.status == "sent" || order.status == "delivered" ?
                    <section className="history-section">
                        <p className="history-row">
                            <span>Numéro de suivi de livraison</span>
                            <span>{order.deliveryNumber}</span>
                        </p>
                        <p className="history-row">
                            <span>Date de livraison</span>
                            <span>{order.deliveryDate}</span>
                        </p>
                    </section> : null
                }

                <button className="add-to-cart-button" type="button" onClick={onClose}>
                    Fermer
                </button>
            </div>
        </div>
    );
}

export default SingleHistory;