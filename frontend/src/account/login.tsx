import "../styles/login.css";
import {Link} from "react-router-dom";
function Login() {
    return(<div className={'background'}>
        <div className={'form'}>
            <h1 className={'form-title'}>Connexion</h1>
            <input className={'input'} type={'email'} placeholder={'Email'}/>
            <input className={'input'} type={'password'} placeholder={'Mot de passe'}/>
            <div className={'lower-form'}>
                <button className={"login-button"}>Se connecter</button>
                <Link className={"link"} to={"/account"}>Créer un compte</Link>
            </div>
        </div>
    </div>);
}

export default Login;