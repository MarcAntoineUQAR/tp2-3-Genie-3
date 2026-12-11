import { useEffect, useState } from "react";
import type { Order } from "../types/orders";
import { STATUS } from "../constants";
import { FetchOrders } from "@/service/ordersService";
import SingleOrder from "./singleOrder";
import InvalidOrder from "./invalidOrder";
import "../styles/history.css";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faTriangleExclamation } from "@fortawesome/free-solid-svg-icons";

function useOrders() {
    const [orders, setOrders] = useState<Order[]>([]);
    const [error, setError] = useState("");

    useEffect(() => {
        FetchOrders()
            .then(setOrders)
            .catch((e: Error) => setError(e.message));
    }, []);

    return { orders, error };
}

function ListOrder() {
    const { orders, error } = useOrders();

    const [selected, setSelected] = useState<Order | null>(null);

    const activeOrders = orders.filter(
        order =>
            order.status !== "delivered" &&
            order.status !== "cancelled"
    );

    return (
        <main className="product-details-page">
            <div className="history">
                <h1 className="history-title">Commandes en cours</h1>

                <section className="history-list">
                    {error ? (
                        <p className="catalogue-empty">{error}</p>
                    ) : activeOrders.length === 0 ? (
                        <p className="catalogue-empty">Aucune commande.</p>
                    ) : (
                        activeOrders.map((order) => (
                            <button
                                key={order.id}
                                className="history-item"
                                type="button"
                                onClick={() => setSelected(order)}
                            >
                                <span className="history-item-number">
                                    Commande #{order.id}
                                </span>

                                <span className="history-item-date">
                                    Date : {order.orderDate}
                                </span>

                                {order.status === "alert" && (
                                    <span className="history-status-alert-icon">
                                        <FontAwesomeIcon icon={faTriangleExclamation} />
                                    </span>
                                )}

                                <span
                                    className={`history-status history-status-${order.status}`}
                                >
                                    {STATUS[order.status]}
                                </span>
                            </button>
                        ))
                    )}
                </section>
            </div>

            {selected &&
                (selected.status === "alert" ? (
                    <InvalidOrder
                        order={selected}
                        onClose={() => setSelected(null)}
                    />
                ) : (
                    <SingleOrder
                        order={selected}
                        onClose={() => setSelected(null)}
                    />
                ))}
        </main>
    );
}

export default ListOrder;