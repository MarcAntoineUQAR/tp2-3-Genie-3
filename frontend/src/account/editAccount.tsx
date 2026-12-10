import "../styles/account.css";
import {FontAwesomeIcon} from "@fortawesome/react-fontawesome";
import {faPenToSquare, faTrash, faX, faPlus, faStar} from "@fortawesome/free-solid-svg-icons";
import {useEffect, useState} from "react";
import AddressModal from "../components/AddressModal";

function EditAccount() {
    type Location = {
        id: number;
        isPrincipal: boolean;
        street: string;
        city: string;
        postalCode: string;
        country: string;
        houseNumber: number;
        apartmentNumber?: number;
    };

    type Account = {
        id: number;
        name: string;
        email: string;
        telephone: string;
        locations: Location[]
    };


    const [adresses, setAdresses] = useState<Location[]>([]);
    const [showModal, setShowModal] = useState(false);
    const [selectedAddress, setSelectedAddress] = useState<Location | null>(null);

    const [account, setAccount] = useState<Account | null>(null);
    const [error, setError] = useState("");
    const [success, setSuccess] = useState("");

    const handleDeleteAddress = async (addressId: number) => {
        try {
            const response = await fetch(`/api/address?addressId=${addressId}`,
                {
                    method: "DELETE",
                    credentials: "include",
                });

            if (!response.ok)
            {
                setError("Impossible de supprimer l'adresse");
                setSuccess("");
                return;
            }

            setError("");
            setSuccess("Adresse supprimée!")
            setAdresses(current => current.filter(address => address.id !== addressId));
        }
        catch (error) {
            console.log(error);
        }
    }

    const loadAccount = async () => {
        const response = await fetch("/api/account/", {
            method: "GET",
            credentials: "include",
        });

        if (response.ok) {
            const data = await response.json();
            setAccount(data);
            setAdresses(data.locations);
            console.log(data);
        }
    };

    useEffect(() => {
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
                        <input value={account?.name ?? ""} onChange={(e) => setAccount({...account!, name: e.target.value})} id={"name"} className={'input'}/>
                    </div>
                    <div className={"form-group"}>
                        <label htmlFor={"email"}>Email</label>
                        <input value={account?.email ?? ""} onChange={(e) => setAccount({...account!, email: e.target.value})} id={"email"} className={'input'} type={'email'}/>
                    </div>
                    <div className={"form-group"}>
                        <label htmlFor={"tel"}>Téléphone</label>
                        <input value={account?.telephone ?? ""} onChange={(e) => setAccount({...account!, telephone: e.target.value})} id={"tel"} className={'input'} type="tel"/>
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
                        {adresses.map((address) => (
                            <div key={address.id} className="address-row">
                                <div title={"Principal"} className={"star-column"}>
                                    {address.isPrincipal && (<FontAwesomeIcon icon={faStar} />)}
                                </div>
                                <div className="form-group">
                                    <input className="input" value={`${address.houseNumber} ${address.street}, ${address.city}, ${address.postalCode}, ${address.country}`} readOnly/>
                                </div>
                                <button className={"inline-button"} onClick={() => {
                                    setSelectedAddress(address);
                                    setShowModal(true);
                                }}>
                                    <FontAwesomeIcon icon={faPenToSquare}/>
                                </button>
                                <button onClick={() => handleDeleteAddress(address.id)} className={"inline-button"}>
                                    <FontAwesomeIcon icon={faTrash}/>
                                </button>
                            </div>
                        ))}
                    </div>
                    <button className={"submit-button"} onClick={() => {
                        setSelectedAddress(null);
                        setShowModal(true);
                    }}><FontAwesomeIcon icon={faPlus}/>Ajouter une adresse
                    </button>
                </div>
            </div>
            {
                showModal && (<AddressModal address={selectedAddress} onClose={() => setShowModal(false)} onSave={async (address) => {
                    if (address.id === 0) {
                        if (address.id === 0)
                        {
                            const response = await fetch("/api/address", {
                                method: "POST",
                                headers: {
                                    "Content-Type": "application/json"
                                },
                                credentials: "include",
                                body: JSON.stringify(address)
                            });

                            if (!response.ok)
                            {
                                setError("Impossible d'ajouter l'adresse");
                                return;
                            }

                            await loadAccount();
                            setSuccess("Adresse ajoutée!");
                            setError("");
                        }
                    }
                    else
                    {
                        const response = await fetch(
                            `/api/address?addressId=${address.id}`,
                            {
                                method: "PUT",
                                headers: {
                                    "Content-Type": "application/json"
                                },
                                credentials: "include",
                                body: JSON.stringify(address)
                            }
                        );

                        if (!response.ok)
                        {
                            setSuccess("");
                            setError("Impossible de modifier l'adresse");
                            return;
                        }

                        await loadAccount();
                        setSuccess("Adresse modifiée!");
                        setError("");
                    }
                    setShowModal(false);
                }}/>)
            }
        </div>);
}

export default EditAccount;