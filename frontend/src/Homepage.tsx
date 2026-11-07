import { Routes, Route, Link } from 'react-router-dom';
import EditAccount from "./account/editAccount";
import Catalogue from "./products/Catalogue";

import {productsMockData} from "./mockData/products";

function Home() {
    return <h1>Accueil</h1>;
}
function Homepage() {
    return (
        <>
            <nav>
                <Link to="/">Home</Link>
                <Link to="/edit-account"></Link>
                <Link to="/products">Produits</Link>
            </nav>

            <Routes>
                <Route path="/" element={<Home/>}/>
                <Route path="/edit-account" element={<EditAccount/>}/>
                <Route path="/products" element={<Catalogue products={productsMockData}/>}/>
            </Routes>
        </>
    );
}

export default Homepage
