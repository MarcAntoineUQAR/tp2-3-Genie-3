import { Routes, Route, Link } from 'react-router-dom';
import Login from "./account/login";
import NewAccount from "./account/newAccount";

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
            </nav>

            <Routes>
                <Route path="/" element={<Home/>}/>
                <Route path="/login" element={<Login/>}/>
                <Route path="/account" element={<NewAccount/>}/>
            </Routes>
        </>
    );
}

export default Homepage
