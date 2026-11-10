import { Routes, Route, Link } from 'react-router-dom';
import EditAccount from "./account/editAccount";
import Catalogue from "./products/catalogue";
import ProductDetails from "./products/productDetails";
import ShoppingCart from "./payment/shoppingCart";
import ListHistory from "./order/listHistory";
import CheckoutForm from "./checkout/checkoutForm";

import {productsMockData} from "./mockData/products";
import {ordersMockData} from "./mockData/orders";
import { checkoutPropsMock } from './mockData/checkout';

const cartTemporaire = [
    { product: productsMockData[0], quantity: 1 },
    { product: productsMockData[1], quantity: 2 },
    { product: productsMockData[2], quantity: 1 },
];

function Home() {
    return <h1>Accueil</h1>;
}
function Homepage() {
    return (
        <>
            <nav>
                <Link to="/">Home</Link>
                <Link to="/edit-account">Modifier compte</Link>
                <Link to="/products">Produits</Link>
                <Link to="/cart">Panier</Link>
                <Link to="/history">Historique</Link>
            </nav>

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

                <Route path="/product/1" element={<ProductDetails product={productsMockData[0]} onAddToCart={() => {}}/>}/>
                <Route path="/checkout" element={<CheckoutForm {...checkoutPropsMock}/>} />
            </Routes>
        </>
    );
}

export default Homepage