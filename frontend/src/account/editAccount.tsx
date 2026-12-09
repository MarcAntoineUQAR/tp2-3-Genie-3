import "../styles/account.css";
import {FontAwesomeIcon} from "@fortawesome/react-fontawesome";
import {faPenToSquare, faFloppyDisk, faTrash, faX, faPlus} from "@fortawesome/free-solid-svg-icons";
import {useEffect, useState} from "react";

function EditAccount() {
    type Account = {
        id: number;
        name: string;
        email: string;
        telephone: string;
    };

    const [editingIndex, setEditingIndex] = useState<number | null>(null);
    const [adresses, setAdresses] = useState<string[]>([
        "102 rue des singes, Lévis, Qc, Canada",
        "103 rue des elephants, Lévis, Qc, Canada",
        "104 rue des lions, Lévis, Qc, Canada"
    ]);
    const [editValue, setEditValue] = useState("");
    const [addAddress, changeDisplayAddAddress] = useState(false);
    const [newAddress, setNewAddress] = useState("");

    const [account, setAccount] = useState<Account | null>(null);
    const [error, setError] = useState("");
    const [success, setSuccess] = useState("");

    useEffect(() => {
        const loadAccount = async () => {
            const response = await fetch("/api/account/", {
                method: "GET",
                credentials: "include",
            });

            if (response.ok) {
                const data = await response.json();
                setAccount(data);
                console.log(data);
            }
        };

        loadAccount();
    }, []);

    const handleEditAccount = async (e: { preventDefault: () => void }) => {
        e.preventDefault();
        setError("");
        setSuccess("");
        try {
            const response = await fetch("/api/account", {
                method: "PUT",
                headers: {
                    "Content-Type": "application/json",
                },
                credentials: "include",
                body: JSON.stringify({
                    name: account?.name,
                    email: account?.email,
                    phone: account?.telephone
                }),
            });
            if (!response.ok) {
                const error = await response.json();
                setError(error.title);
                setSuccess("");
                return;
            }

            setSuccess("Compte mis à jour!");
            setError("");
        }
        catch {
            setError("Impossible de se connecter au serveur");
            setSuccess("");
        }
    }

    return (
        <div className="background">
            <div className={"form-cluster"}>
                <form onSubmit={handleEditAccount} className={'form'}>
                    <h1 className={'form-title'}>Modification d'un compte</h1>
                    <div className={"form-group"}>
                        <label htmlFor={"name"}>Nom</label>
                        <input value={account?.name ?? ""} onChange={(e) => setAccount({...account!, name: e.target.value})} id={"name"} className={'input'} placeholder={'admin'}/>
                    </div>
                    <div className={"form-group"}>
                        <label htmlFor={"email"}>Email</label>
                        <input value={account?.email ?? ""} onChange={(e) => setAccount({...account!, email: e.target.value})} id={"email"} className={'input'} type={'email'} placeholder={'admin123@gmail.com'}/>
                    </div>
                    <div className={"form-group"}>
                        <label htmlFor={"tel"}>Téléphone</label>
                        <input value={account?.telephone ?? ""} onChange={(e) => setAccount({...account!, telephone: e.target.value})} id={"tel"} className={'input'} type="tel" placeholder={'418-900-8371'}/>
                    </div>
                    <div className={'lower-form'}>
                        <button className={"submit-button"}>Modifier</button>
                    </div>
                    {error && (
                        <p className={"error-message"}>
                            {error}
                        </p>
                    )}
                    {success && (
                        <p className={"success-message"}>
                            {success}
                        </p>
                    )}
                </form>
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