import {Routes, Route, Link, Navigate} from 'react-router-dom';
import EditAccount from "./account/editAccount";
import Catalogue from "./products/catalogue";
import ProductDetails from "./products/productDetails";
import ShoppingCart from "./payment/shoppingCart";
import ListHistory from "./order/listHistory";
import CheckoutForm from "./checkout/checkoutForm";
import ListOrder from "./order/listOrder";

import "./styles/homepage.css";
import {FontAwesomeIcon} from "@fortawesome/react-fontawesome";
import {faCartShopping, faRightFromBracket} from "@fortawesome/free-solid-svg-icons";
import Login from "./account/login";
import ProtectedRoute from "./ProtectedRoute";
import { useNavigate } from "react-router-dom";
import { useEffect, useState } from "react";
import { CART_CHANGED, getCart } from "./payment/cartService";

function useCartCount() {
    const [cartCount, setCartCount] = useState(0);

    useEffect(() => {
        const loadCartCount = () => {
            getCart()
                .then((cart) => setCartCount(cart.items.reduce((sum, item) => sum + item.quantity, 0)))
                .catch(() => setCartCount(0));
        };

        loadCartCount();
        window.addEventListener(CART_CHANGED, loadCartCount);
        return () => window.removeEventListener(CART_CHANGED, loadCartCount);
    }, []);

    return cartCount;
}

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

function Homepage() {
    const navigate = useNavigate();
    const cartCount = useCartCount();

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
                        <Link to="/cart" className="cart-link">
                            <FontAwesomeIcon icon={faCartShopping}/>
                            {cartCount > 0 && <span className="cart-badge">{cartCount}</span>}
                        </Link>
                        <a onClick={handleLogout}><FontAwesomeIcon icon={faRightFromBracket}/></a>
                    </div>
                </nav>
            </div>


            <Routes>
                <Route path="/" element={<ProtectedRoute><Home/></ProtectedRoute>}/>
                <Route path="/edit-account" element={<ProtectedRoute><EditAccount/></ProtectedRoute>}/>
                <Route path="/products" element={<ProtectedRoute><Catalogue/></ProtectedRoute>}/>
                <Route path="/cart" element={<ProtectedRoute><ShoppingCart/></ProtectedRoute>}/>
                <Route path="/history" element={<ProtectedRoute><ListHistory/></ProtectedRoute>}/>
                <Route path="/order" element={<ProtectedRoute><ListOrder/></ProtectedRoute>}/>

                <Route path="/products/:id" element={<ProtectedRoute><ProductDetails/></ProtectedRoute>}/>
                <Route path="/checkout" element={<ProtectedRoute><CheckoutForm/></ProtectedRoute>}/>
                <Route path="/login" element={<Login/>}/>
                <Route path="*" element={<Navigate to="/404" replace />} />

            </Routes>
        </>
    );
}

export default Homepage