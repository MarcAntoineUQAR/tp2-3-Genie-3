import { Routes, Route, Link } from 'react-router-dom';
import Login from "./account/login";
import NewAccount from "./account/newAccount";
import Catalogue from "./products/Catalogue";
import ProductDetails from "./products/productDetails";

// Mock data
import {productsMockData} from "./mockData/products";

function Home() {
    return <h1>Accueil</h1>;
}
function Homepage() {
    return (
        <>
            <nav>
                <Link to="/">Home</Link>
                <Link to="/login">Connexion</Link>
                <Link to="/account">Création de compte</Link>
                <Link to="/products">Produits</Link>
            </nav>

            <Routes>
                <Route path="/" element={<Home/>}/>
                <Route path="/login" element={<Login/>}/>
                <Route path="/account" element={<NewAccount/>}/>
                <Route path="/products" element={<Catalogue products={productsMockData}/>}/>

                <Route path="/product/1" element={<ProductDetails product={productsMockData[0]} onAddToCart={() => {}}/>}/>
            </Routes>
        </>
    );
}

export default Homepage
