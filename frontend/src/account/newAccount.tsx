import "../styles/account.css";
function NewAccount() {
    return(<div className={'background'}>
        <div className={'form'}>
            <h1 className={'form-title'}>Création d'un nouveau compte</h1>
            <div className={'form-group'}>
                <label htmlFor={"name"}>Nom</label>
                <input id={"name"} className={'input'} placeholder={'Nom'}/>
            </div>
            <div className={"form-group"}>
                <label htmlFor={"email"}>Adresse courriel</label>
                <input id={"email"} className={'input'} type={'email'} placeholder={'Email'}/>
            </div>
            <div className={"form-group"}>
                <label htmlFor={"mdp"}>Mot de passe</label>
                <input id={"mdp"} className={'input'} type={'password'} placeholder={'Mot de passe'}/>
            </div>
            <div className={"form-group"}>
                <label htmlFor={"adresse"}>Adresse principale</label>
                <input id={"adresse"} className={'input'} placeholder={'Adresse principale'}/>
            </div>
            <div className={"form-group"}>
                <label htmlFor={"tel"}>Numéro de téléphone</label>
                <input id={"tel"} className={'input'} type="number" placeholder={'Numéro de telephone'}/>
            </div>
            <div className={'lower-form'}>
                <button className={"submit-button"}>Créer</button>
            </div>
        </div>
    </div>);
}

export default NewAccount;