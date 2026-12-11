import type {SingleHistoryProps} from "../types/orders";
import {ORDER_ITEM_STATUS, OrderItemStatus, STATUS} from "../constants";
import "../styles/products.css";
import "../styles/history.css";
import {Link} from "react-router-dom";

const money = (amount: number) => `${amount.toFixed(2)} $`;

function InvalidOrder({order, onClose}: SingleHistoryProps) {
    return (
        <div className="history-overlay" onClick={onClose}>
            <div className="history-modal-invalid" onClick={(e) => e.stopPropagation()}>
                <h2 className="history-modal-title">Commande #{order.id} <span className="history-status-alert-color">INDISPONIBLE</span></h2>
                <section className="history-section"><p className="history-row">La commande est bloquée car des produits sont indisponibles
                    pour le moment. Vous pouvez annuler la commande ou continuer la commande avec les produits
                    disponibles. Vous allez être remboursé le montant des produits indisponibles.</p>
                </section>
                <section className="history-section">
                    {order.items.map(({product, quantity, status}) => (
                        <p key={product.id} className="history-row">
                            <Link to={`/products/${product.id}`}><span>{quantity} × {product.name}</span></Link>
                            <span>{money(product.price)} / unité</span>
                            <span className={`history-modal-invalid-${status.toLowerCase()}`}>
                                    {ORDER_ITEM_STATUS[status]}
                            </span>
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
                        <span>Adresse</span>
                        <span>{order.address}</span>
                    </p>
                    <p className="history-row">
                        <span>Statut</span>
                        <span>{STATUS[order.status]}</span>
                    </p>
                </section>
                <section className="history-section">
                    <p className="history-row">
                        <button className="add-to-cart-button">Annuler la commande</button>
                        <button className="add-to-cart-button">Commande partielle</button>
                    </p>
                </section>

                <button className="add-to-cart-button" type="button" onClick={onClose}>
                    Fermer
                </button>
            </div>
        </div>
    );
}

export default InvalidOrder;