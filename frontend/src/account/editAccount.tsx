import "../styles/account.css";

function EditAccount() {
    return (
        <div className="background">
            <div className={'form'}>
                <h1 className={'form-title'}>Modification d'un compte</h1>
                <div className={"form-group"}>
                    <label htmlFor={"name"}>Nom</label>
                    <input id={"name"} className={'input'} placeholder={'admin'}/>
                </div>
                <div className={"form-group"}>
                    <label htmlFor={"email"}>Email</label>
                    <input id={"email"} className={'input'} type={'email'} placeholder={'admin123@gmail.com'}/>
                </div>
                <div className={"form-group"}>
                    <label htmlFor={"pwd"}>Email</label>
                    <input id={"pwd"} className={'input'} type={'password'} placeholder={'Admin123*'}/>
                </div>
                <div className={"form-group"}>
                    <label htmlFor={"adresse"}>Adresse</label>
                    <input id={"adresse"} className={'input'} placeholder={'1203 rue des singes, Lévis, Qc, Canada'}/>
                </div>
                <div className={"form-group"}>
                    <label htmlFor={"tel"}>Téléphone</label>
                    <input id={"tel"} className={'input'} type="number" placeholder={'418-900-8371'}/>
                </div>
                <div className={'lower-form'}>
                    <button className={"submit-button"}>Modifier</button>
                </div>
            </div>
        </div>);
}

export default EditAccount;