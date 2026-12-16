import type { Address } from "../types/checkout";

interface LocationResponse {
    id: number;
    isPrincipal: boolean;
    street: string;
    city: string;
    postalCode: string;
    country: string;
    houseNumber: number;
    apartmentNumber: number | null;
}

const toAddress = (location: LocationResponse): Address => {
    const apartment = location.apartmentNumber ? `, app. ${location.apartmentNumber}` : "";

    return {
        id: String(location.id),
        fullAddress: `${location.houseNumber} ${location.street}${apartment}, ${location.city}, ${location.postalCode}, ${location.country}`,
    };
};

export async function FetchAddresses(): Promise<Address[]> {
    const response = await fetch("/api/account", { credentials: "include" });

    if (!response.ok) {
        throw new Error(`Une erreur s'est produite lors du chargement des adresses (${response.status})`);
    }

    const data: { locations: LocationResponse[] } = await response.json();

    return data.locations
        .sort((a, b) => Number(b.isPrincipal) - Number(a.isPrincipal))
        .map(toAddress);
}