import { faX } from '@fortawesome/free-solid-svg-icons'
import {FontAwesomeIcon} from "@fortawesome/react-fontawesome";
import {useEffect, useState} from "react";
import {Address} from "../types/checkout";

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

type AddressModalProps = {
    address: Location | null;
    onClose: () => void;
    onSave: (address: Location) => void;
};


function AddressModal({
                          address,
                          onClose,
                          onSave
                      }: AddressModalProps) {
    const [formData, setFormData] = useState<Location>({
        id: address?.id ?? 0,
        isPrincipal: address?.isPrincipal ?? false,
        street: address?.street ?? "",
        city: address?.city ?? "",
        postalCode: address?.postalCode ?? "",
        country: address?.country ?? "",
        houseNumber: address?.houseNumber ?? 0,
        apartmentNumber: address?.apartmentNumber
    });

    useEffect(() => {
        setFormData({
            id: address?.id ?? 0,
            isPrincipal: address?.isPrincipal ?? false,
            street: address?.street ?? "",
            city: address?.city ?? "",
            postalCode: address?.postalCode ?? "",
            country: address?.country ?? "",
            houseNumber: address?.houseNumber ?? 0,
            apartmentNumber: address?.apartmentNumber
        });
    }, [address])

    const handleSubmitForm = async (e: { preventDefault: () => void }) => {
        e.preventDefault();

        onSave(formData);
    }

    return (
        <div className="modal-overlay">
            <div className="modal">
                <div className="modal-header">
                    <h2>
                        {address
                            ? "Modifier une adresse"
                            : "Ajouter une adresse"}
                    </h2>
                    <button type="button" className="inline-button" onClick={onClose}>
                        <FontAwesomeIcon icon={faX}/>
                    </button>
                </div>
                <form className="modal-form">
                    <div className="form-group">
                        <label htmlFor="street">Rue</label>
                        <input className="input" value={formData.street} id="street"
                               onChange={(e) => setFormData({...formData, street: e.target.value})}/>
                    </div>
                    <div className="form-group">
                        <label htmlFor="city">Ville</label>
                        <input className="input" value={formData.city} id="city"
                               onChange={(e) => setFormData({...formData, city: e.target.value})}/>
                    </div>
                    <div className="form-group">
                        <label htmlFor="postalCode">Code Postal</label>
                        <input className="input" value={formData.postalCode} id="postalCode"
                               onChange={(e) => setFormData({...formData, postalCode: e.target.value})}/>
                    </div>
                    <div className="form-group">
                        <label htmlFor="country">Pays</label>
                        <input className="input" value={formData.country} id="country"
                               onChange={(e) => setFormData({...formData, country: e.target.value})}/>
                    </div>
                    <div className="form-group">
                        <label htmlFor="houseNumber">Numéro de porte</label>
                        <input type="number" className="input" value={formData.houseNumber} id="houseNumber"
                               onChange={(e) => setFormData({
                                   ...formData,
                                   houseNumber: parseInt(e.target.value) || 0
                               })}/>
                    </div>
                    <div className="form-group">
                        <label htmlFor="apartmentNumber">Numéro d'appartement (Optionnel)</label>
                        <input type="number" className="input" value={formData.apartmentNumber} id="apartmentNumber"
                               onChange={(e) =>
                                   setFormData({
                                       ...formData,
                                       apartmentNumber:
                                           e.target.value === ""
                                               ? undefined
                                               : parseInt(e.target.value)
                                   })
                               }/>
                    </div>
                    <label className="checkbox-label">
                        <input
                            type="checkbox"
                            checked={formData.isPrincipal}
                            onChange={(e) =>
                                setFormData({
                                    ...formData,
                                    isPrincipal: e.target.checked
                                })
                            }
                        />
                        Adresse principale
                    </label>
                    <div className="modal-button-section">
                        <button className="submit-button" type="submit" onClick={handleSubmitForm}>
                            {address ? "Modifier" : "Ajouter"}
                        </button>
                    </div>
                </form>
            </div>
        </div>
    );
}

export default AddressModal;