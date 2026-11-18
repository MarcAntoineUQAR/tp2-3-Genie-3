import { Routes, Route, Link } from 'react-router-dom';
import EditAccount from "./account/editAccount";
import Catalogue from "./products/catalogue";
import ProductDetails from "./products/productDetails";
import ShoppingCart from "./payment/shoppingCart";
import ListHistory from "./order/listHistory";
import CheckoutForm from "./checkout/checkoutForm";
import ListOrder from "./order/listOrder";

import "./styles/homepage.css";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faCartShopping, faRightFromBracket } from "@fortawesome/free-solid-svg-icons";


import {productsMockData} from "./mockData/mockProducts";
import {ordersMockData} from "./mockData/mockOrders";
import { checkoutPropsMock } from './mockData/mockCheckout';
import Login from "./account/login";
import {ordersMockData2} from "./mockData/orders-2";

const cartTemporaire = [
    { product: productsMockData[0], quantity: 1 },
    { product: productsMockData[1], quantity: 2 },
    { product: productsMockData[2], quantity: 1 },
];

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
                        <Link to="/login"><FontAwesomeIcon icon={faRightFromBracket}/></Link>
                    </div>
                </nav>
            </div>


            <Routes>
                <Route path="/" element={<Home/>}/>
                <Route path="/edit-account" element={<EditAccount/>}/>
                <Route path="/products" element={<Catalogue products={productsMockData}/>}/>
                <Route path="/cart" element={
                        <ShoppingCart
                        items={cartTemporaire}
                        onQuantityChange={() => {}}
                        onRemove={() => {}}
                        onCheckout={() => {}}
                    />
                }/>
                <Route path="/history" element={<ListHistory orders={ordersMockData}/>}/>
                <Route path="/order" element={<ListOrder orders={ordersMockData2}/>}/>

                <Route path="/product/1" element={<ProductDetails product={productsMockData[0]} onAddToCart={() => {}}/>}/>
                <Route path="/checkout" element={<CheckoutForm {...checkoutPropsMock}/>} />
                <Route path="/login" element={<Login/>}/>
            </Routes>
        </>
    );
}

export default Homepage