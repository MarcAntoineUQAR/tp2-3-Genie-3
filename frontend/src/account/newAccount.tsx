import "../styles/account.css";

import { useState} from "react";
import { useNavigate } from "react-router-dom";

function NewAccount() {
    const [email, setEmail] = useState("");
    const [password, setPassword] = useState("");
    const [nom, setNom] = useState("");
    const [telephone, setTelephone] = useState("");
    const [error, setError] = useState("");
    const navigate = useNavigate();

    const handleCreateAccount = async (e: { preventDefault: () => void; }) => {
        e.preventDefault();
        setError("");
        try {
            const response = await fetch("/api/auth/register", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json",
                },
                credentials: "include",
                body: JSON.stringify({
                    Name: nom,
                    Email: email,
                    Password: password,
                    Phone: telephone,
                }),
            });

            if (!response.ok) {
                const error = await response.json();
                setError(error.title);
                return;
            }

            navigate("/login");
        }
        catch {
            setError("Impossible de se connecter au serveur")
        }
    }

    return(<div className={'background'}>
        <form onSubmit={handleCreateAccount} className={'form'}>
            <h1 className={'form-title'}>Création d'un nouveau compte</h1>
            <div className={'form-group'}>
                <label htmlFor={"name"}>Nom</label>
                <input onChange={(e) => setNom(e.target.value)} id={"name"} className={'input'} placeholder={'Nom'}/>
            </div>
            <div className={"form-group"}>
                <label htmlFor={"email"}>Adresse courriel</label>
                <input onChange={(e) => setEmail(e.target.value)} id={"email"} className={'input'} type={'email'} placeholder={'Email'}/>
            </div>
            <div className={"form-group"}>
                <label htmlFor={"mdp"}>Mot de passe</label>
                <input onChange={(e) => setPassword(e.target.value)} id={"mdp"} className={'input'} type={'password'} placeholder={'Mot de passe'}/>
            </div>
            <div className={"form-group"}>
                <label htmlFor={"tel"}>Numéro de téléphone</label>
                <input onChange={(e) => setTelephone(e.target.value)} id={"tel"} className={'input'} placeholder={'Numéro de telephone'}/>
            </div>
            <div className={'lower-form'}>
                <button className={"submit-button"}>Créer</button>
            </div>
            {error && (
                <p className={"error-message"}>
                    {error}
                </p>
            )}
        </form>
    </div>);
}

export default NewAccount;