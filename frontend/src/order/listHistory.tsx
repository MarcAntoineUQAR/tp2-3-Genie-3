import { useEffect, useState } from "react";
import type { Order } from "../types/orders";
import { STATUS } from "../constants";
import { FetchOrders } from "../service/ordersService";
import SingleHistory from "./singleHistory";
import "../styles/products.css";
import "../styles/history.css";

function useOrderHistory() {
    const [orders, setOrders] = useState<Order[]>([]);
    const [error, setError] = useState("");

    useEffect(() => {
        FetchOrders()
            .then(setOrders)
            .catch((e: Error) => setError(e.message));
    }, []);

    return { orders, error };
}

function ListHistory() {
    const { orders, error } = useOrderHistory();
    const [selected, setSelected] = useState<Order | null>(null);

    return (
        <main className="product-details-page">
            <div className="history">
                <h1 className="history-title">Historique des commandes</h1>

                <section className="history-list">
                    {error ? (
                        <p className="catalogue-empty">{error}</p>
                    ) : orders.length === 0 ? (
                        <p className="catalogue-empty">Aucune commande.</p>
                    ) : (
                        orders.map((order) => (
                            console.log(order),
                            <button
                                key={order.id}
                                className="history-item"
                                type="button"
                                onClick={() => setSelected(order)}
                            >
                                <span className="history-item-number">Commande #{order.id}</span>
                                <span className="history-item-date">Livraison : {order.deliveryDate}</span>
                                <span className={`history-status history-status-${order.status}`}>
                                    {STATUS[order.status]}
                                </span>
                            </button>
                        ))
                    )}
                </section>
            </div>

            {selected && <SingleHistory order={selected} onClose={() => setSelected(null)} />}
        </main>
    );
}

export default ListHistory;