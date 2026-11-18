import type {SingleHistoryProps} from "../Types/orders";
import {STATUS} from "../constants";
import "../styles/products.css";
import "../styles/history.css";

const money = (amount: number) => `${amount.toFixed(2)} $`;

function SingleOrder({order, onClose}: SingleHistoryProps) {
    return (
        <div className="history-overlay" onClick={onClose}>
            <div className="history-modal" onClick={(e) => e.stopPropagation()}>
                <h2 className="history-modal-title">Commande #{order.id}</h2>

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
                        <p className="history-row">
                            <span>Mode de livraison</span>
                            <span>{order.deliveryMode}</span>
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

export default SingleOrder;