import "../styles/account.css";
import {FontAwesomeIcon} from "@fortawesome/react-fontawesome";
import {faPenToSquare, faFloppyDisk, faTrash, faX, faPlus} from "@fortawesome/free-solid-svg-icons";
import {useState} from "react";

function EditAccount() {
    const [editingIndex, setEditingIndex] = useState<number | null>(null);
    const [adresses, setAdresses] = useState<string[]>([
        "102 rue des singes, Lévis, Qc, Canada",
        "103 rue des elephants, Lévis, Qc, Canada",
        "104 rue des lions, Lévis, Qc, Canada"
    ]);
    const [editValue, setEditValue] = useState("");
    const [addAddress, changeDisplayAddAddress] = useState(false);
    const [newAddress, setNewAddress] = useState("");

    return (
        <div className="background">
            <div className={"form-cluster"}>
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
                        <label htmlFor={"pwd"}>Mot de passe</label>
                        <input id={"pwd"} className={'input'} type={'password'} placeholder={'Admin123*'}/>
                    </div>
                    <div className={"form-group"}>
                        <label htmlFor={"tel"}>Téléphone</label>
                        <input id={"tel"} className={'input'} type="number" placeholder={'418-900-8371'}/>
                    </div>
                    <div className={'lower-form'}>
                        <button className={"submit-button"}>Modifier</button>
                    </div>
                </div>
                <div className="address-zone">
                    <div className={"form"}>
                        <h1 className={"form-title"}>Adresses de livraison</h1>
                        {adresses.map((address, index) => (
                            <div key={index} className="address-row">
                                <div className="form-group">
                                    <input className="input" value={editingIndex === index ? editValue : address}
                                           readOnly={editingIndex !== index}
                                           onChange={(e) => setEditValue(e.target.value)}/>
                                </div>
                                {editingIndex !== index ?
                                    (<button className={"inline-button"} onClick={() => {
                                        setEditingIndex(index);
                                        setEditValue(address)
                                    }}>
                                        <FontAwesomeIcon icon={faPenToSquare}/>
                                    </button>) :
                                    (<button className={"inline-button"} onClick={() => {
                                        const updated = [...adresses];
                                        updated[index] = editValue;
                                        setAdresses(updated);
                                        setEditingIndex(null);
                                    }}>
                                        <FontAwesomeIcon icon={faFloppyDisk}/>
                                    </button>)
                                }
                                <button className={"inline-button"}>
                                    <FontAwesomeIcon icon={faTrash}/>
                                </button>
                            </div>
                        ))}
                    </div>
                    <button className={"submit-button"} onClick={() => {
                        changeDisplayAddAddress(true)
                    }}><FontAwesomeIcon icon={faPlus}/>Ajouter une adresse
                    </button>
                    {
                        addAddress ?
                            <div className={"form"}>
                                <div className="address-row">
                                    <div className="form-group">
                                        <input value={newAddress} onChange={(e) => setNewAddress(e.target.value)} className="input"/>
                                    </div>
                                    <button onClick={() => {
                                        setAdresses([...adresses, newAddress]);
                                        setNewAddress("");
                                        changeDisplayAddAddress(false);
                                    }} className={"inline-button"}><FontAwesomeIcon icon={faFloppyDisk}/>
                                    </button>
                                    <button className={"inline-button"}
                                            onClick={() => changeDisplayAddAddress(false)}>
                                        <FontAwesomeIcon icon={faX}/></button>
                                </div>
                            </div> : null
                    }
                </div>
            </div>
        </div>);
}

export default EditAccount;