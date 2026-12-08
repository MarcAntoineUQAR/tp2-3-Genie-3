import "../styles/login.css";
import {Link, redirect} from "react-router-dom";
import { useState } from "react";
import { useNavigate } from "react-router-dom";

function Login() {
    const [email, setEmail] = useState("");
    const [password, setPassword] = useState("");
    const [error, setError] = useState("")
    const navigate = useNavigate();

    const handleLogin = async (e: { preventDefault: () => void; }) => {
        e.preventDefault();
        setError("");
        try {
            const response = await fetch("/api/auth/login", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json",
                },
                credentials: "include",
                body: JSON.stringify({
                    Email: email,
                    Password: password,
                }),
            });
            if (!response.ok) {
                const error = await response.json();
                setError(error.title);
                return;
            }

            navigate("/");
        }
        catch {
            setError("Impossible de se connecter au serveur")
        }
    }

    return(<div className={'background'}>
        <form onSubmit={handleLogin} className={'form'}>
            <h1 className={'form-title'}>Connexion</h1>
            <input onChange={(e) => setEmail(e.target.value)} className={'input'} type={'email'} placeholder={'Email'} required />
            <input onChange={(e) => setPassword(e.target.value)} name="password" className={'input'} type={'password'} placeholder={'Mot de passe'} required />
            <div className={'lower-form'}>
                <button className={"login-button"}>Se connecter</button>
                <Link type="submit" className={"link"} to={"/account"}>Créer un compte</Link>
            </div>
            {error && (
                <p className={"error-message"}>
                    {error}
                </p>
            )}
        </form>
    </div>);
}

export default Login;