import { useState } from "react";
import type { ListHistoryProps, Order } from "../Types/orders";
import { STATUS } from "../constants";
import SingleOrder from "./singleOrder";
import InvalidOrder from "./invalidOrder";
import "../styles/history.css";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faTriangleExclamation } from "@fortawesome/free-solid-svg-icons";

function ListOrder({ orders }: ListHistoryProps) {
    const [selected, setSelected] = useState<Order | null>(null);

    return (
        <main className="product-details-page">
            <div className="history">
                <h1 className="history-title">Commandes en cours</h1>

                <section className="history-list">
                    {orders.length === 0 ? (
                        <p className="catalogue-empty">Aucune commande.</p>
                    ) : (
                        orders.map((order) => (
                            <button
                                key={order.id}
                                className="history-item"
                                type="button"
                                onClick={() => setSelected(order)}
                            >
                                <span className="history-item-number">Commande #{order.id}</span>
                                <span className="history-iem-date">Date : {order.orderDate}</span>
                                { order.status == "alert" ? <span className="history-status-alert-icon"><FontAwesomeIcon icon={faTriangleExclamation}/></span> : null }
                                <span className={`history-status history-status-${order.status}`}>
                                    {STATUS[order.status]}
                                </span>
                            </button>
                        ))
                    )}
                </section>
            </div>

            {selected && (
                selected.status === "alert" ? (
                    <InvalidOrder
                        order={selected}
                        onClose={() => setSelected(null)}
                    />
                ) : (
                    <SingleOrder
                        order={selected}
                        onClose={() => setSelected(null)}
                    />
                )
            )}
        </main>
    );
}

export default ListOrder;