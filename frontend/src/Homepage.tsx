import {Routes, Route, Link, useParams} from 'react-router-dom';
import EditAccount from "./account/editAccount";
import Catalogue from "./products/catalogue";
import ProductDetails from "./products/productDetails";
import ShoppingCart from "./payment/shoppingCart";
import { addToCart } from "./payment/cartService";
import ListHistory from "./order/listHistory";
import CheckoutForm from "./checkout/checkoutForm";
import ListOrder from "./order/listOrder";

import "./styles/homepage.css";
import {FontAwesomeIcon} from "@fortawesome/react-fontawesome";
import {faCartShopping, faRightFromBracket} from "@fortawesome/free-solid-svg-icons";


import {productsMockData} from "./mockData/mockProducts";
import {ordersMockData} from "./mockData/mockOrders";
import {checkoutPropsMock} from './mockData/mockCheckout';
import Login from "./account/login";
import {ordersMockData2} from "./mockData/orders-2";
import ProtectedRoute from "./ProtectedRoute";
import { useNavigate } from "react-router-dom";
import type { Product } from "./types/products";

const handleAddToCart = (product: Product, quantity: number) => addToCart(product.id, quantity);

function Home() {
    return (

        <div className="background">
            <div className="home-content">

                <section className="hero">
                    <h1>Bienvenue sur Lorem Ipsum</h1>

                    <p>
                        Découvrez notre catalogue de produits
                        et gérez facilement vos commandes.
                    </p>
                </section>

                <section className="home-stats">
                    <div className="stat-card">
                        <h2>150+</h2>
                        <p>Produits</p>
                    </div>

                    <div className="stat-card">
                        <h2>24/7</h2>
                        <p>Support</p>
                    </div>

                    <div className="stat-card">
                        <h2>100%</h2>
                        <p>Sécurisé</p>
                    </div>
                </section>

            </div>
        </div>
    );
}

function ProductDetailsRoute() {
    const { id } = useParams();
    const product = productsMockData.find((p) => p.id === id);

    if (!product) {
        return (
            <main className="product-details-page">
                <p className="catalogue-empty">Produit introuvable.</p>
            </main>
        );
    }

    return <ProductDetails product={product} onAddToCart={handleAddToCart}/>;
}

function Homepage() {
    const navigate = useNavigate();

    const handleLogout = async () => {
        await fetch("/api/auth/logout", {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
            },
            credentials: "include",
        });

        navigate("/login");
    }
    return (
        <>
            <div className="navbar">
                <nav>
                    <div className="first-section">
                        <Link to="/"><h2>Lorem Ipsum</h2></Link>
                    </div>
                    <div className="second-section">
                        <Link to="/products">Catalogue</Link>
                        <Link to="/history">Historique</Link>
                        <Link to="/edit-account">Modifier compte</Link>
                        <Link to="/order">Commandes</Link>
                    </div>
                    <div className="third-section">
                        <Link to="/cart"><FontAwesomeIcon icon={faCartShopping}/></Link>
                        <a onClick={handleLogout}><FontAwesomeIcon icon={faRightFromBracket}/></a>
                    </div>
                </nav>
            </div>


            <Routes>
                <Route path="/" element={<ProtectedRoute><Home/></ProtectedRoute>}/>
                <Route path="/edit-account" element={<ProtectedRoute><EditAccount/></ProtectedRoute>}/>
                <Route path="/products" element={<ProtectedRoute><Catalogue products={productsMockData} onAddToCart={handleAddToCart}/></ProtectedRoute>}/>
                <Route path="/cart" element={<ProtectedRoute><ShoppingCart/></ProtectedRoute>}/>
                <Route path="/history" element={<ProtectedRoute><ListHistory orders={ordersMockData}/></ProtectedRoute>}/>
                <Route path="/order" element={<ProtectedRoute><ListOrder orders={ordersMockData2}/></ProtectedRoute>}/>

                <Route path="/product/:id" element={<ProtectedRoute><ProductDetailsRoute/></ProtectedRoute>}/>
                <Route path="/checkout" element={<ProtectedRoute><CheckoutForm {...checkoutPropsMock}/></ProtectedRoute>}/>
                <Route path="/login" element={<Login/>}/>
            </Routes>
        </>
    );
}

export default Homepage