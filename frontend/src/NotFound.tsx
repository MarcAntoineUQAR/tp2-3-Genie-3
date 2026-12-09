import { Link } from "react-router-dom";
import "./styles/notFound.css";

export default function NotFound() {
    return (
        <div className="not-found-page">
            <div className="not-found-card">
                <h1 className="not-found-code">404</h1>
                <h2 className="not-found-title">Page introuvable</h2>
                <p className="not-found-message">
                    La page que vous recherchez n'existe pas ou a été déplacée.
                </p>

                <div className="not-found-actions">
                    <Link to="/" className="not-found-btn">
                        Retour à l'accueil
                    </Link>
                </div>
            </div>
        </div>
    );
}