import "../styles/newAccount.css";
function NewAccount() {
    return(<div className={'background'}>
        <div className={'form'}>
            <h1 className={'form-title'}>Création d'un nouveau compte</h1>
            <input className={'input'} placeholder={'Nom'}/>
            <input className={'input'} type={'email'} placeholder={'Email'}/>
            <input className={'input'} type={'password'} placeholder={'Mot de passe'}/>
            <input className={'input'} placeholder={'Adresse principale'}/>
            <input className={'input'} type="number" placeholder={'Numéro de telephone'}/>
            <div className={'lower-form'}>
                <button className={"create-button"}>Créer</button>
            </div>
        </div>
    </div>);
}

export default NewAccount;