import { useEffect, useState } from "react";
import { DELIVERY_MODES } from "../types/checkout";
import type {
  Address,
  CartItem,
  DeliveryInfo,
  OrderTotals,
  PaymentResult,
} from "../types/checkout";
import * as cartService from "../payment/cartService";
import type { Cart } from "../payment/cartService";
import { FetchAddresses } from "../service/accountService";
import { PlaceOrder } from "../service/ordersService";
import DeliverySection from "./deliverySection";
import SummarySection from "./summarySection";
import PaymentSection from "./paymentSection";
import ConfirmationSection from "./confirmationSection";
import "../styles/checkout.css";

const STEPS = ["Livraison", "Récapitulatif", "Paiement", "Confirmation"];
const CONFIRMATION_STEP = 3;

type ProductId = CartItem["product"]["id"];

function useCheckout() {
  const [step, setStep] = useState(0);
  const [cart, setCart] = useState<Cart | null>(null);
  const [addresses, setAddresses] = useState<Address[]>([]);
  const [delivery, setDelivery] = useState<DeliveryInfo | null>(null);
  const [orderNumber, setOrderNumber] = useState("");
  const [error, setError] = useState("");

  useEffect(() => {
    Promise.all([cartService.getCart(), FetchAddresses()])
        .then(([loadedCart, loadedAddresses]) => {
          setAddresses(loadedAddresses);
          setCart(loadedCart);
        })
        .catch(() => setError("Impossible de charger la commande."));
  }, []);

  const deliveryFee = delivery ? DELIVERY_MODES[delivery.mode].price : 0;
  const totals: OrderTotals = {
    subtotal: cart?.subtotal ?? 0,
    taxes: cart?.taxes ?? 0,
    deliveryFee,
    total: (cart?.total ?? 0) + deliveryFee,
  };

  const updateCart = async (action: () => Promise<Cart>) => {
    try {
      setCart(await action());
      setError("");
    } catch {
      setError("Impossible de mettre à jour le panier.");
    }
  };

  const chooseDelivery = (info: DeliveryInfo) => {
    setDelivery(info);
    setStep(1);
  };

  const pay = async (): Promise<PaymentResult> => {
    if (!delivery) return { approved: false };
    return { approved: true, orderNumber: await PlaceOrder(delivery) };
  };

  const confirmOrder = (number: string) => {
    setOrderNumber(number);
    setStep(CONFIRMATION_STEP);
  };

  return {
    step,
    setStep,
    cart,
    addresses,
    delivery,
    totals,
    orderNumber,
    error,
    chooseDelivery,
    pay,
    confirmOrder,
    changeQuantity: (productId: ProductId, quantity: number) =>
        updateCart(() => cartService.updateQuantity(String(productId), quantity)),
    removeProduct: (productId: ProductId) =>
        updateCart(() => cartService.removeFromCart(String(productId))),
  };
}

function CheckoutForm() {
  const {
    step,
    setStep,
    cart,
    addresses,
    delivery,
    totals,
    orderNumber,
    error,
    chooseDelivery,
    pay,
    confirmOrder,
    changeQuantity,
    removeProduct,
  } = useCheckout();

  if (!cart) {
    return <main className="checkout-page">{error || "Chargement..."}</main>;
  }

  return (
      <main className="checkout-page">
        <div className="checkout">
          <nav className="checkout-tabs">
            {STEPS.map((label, index) => (
                <button
                    key={label}
                    type="button"
                    className={
                        "checkout-tab" +
                        (index === step ? " active" : "") +
                        (index < step ? " done" : "")
                    }
                    disabled={index > step || step === CONFIRMATION_STEP}
                    onClick={() => setStep(index)}
                >
                  {index + 1}. {label}
                </button>
            ))}
          </nav>

          {error && <p className="checkout-error">{error}</p>}

          {step === 0 && (
              <DeliverySection
                  savedAddresses={addresses}
                  value={delivery}
                  onComplete={chooseDelivery}
              />
          )}

          {step === 1 && delivery && (
              <SummarySection
                  items={cart.items}
                  delivery={delivery}
                  totals={totals}
                  onQuantityChange={changeQuantity}
                  onRemove={removeProduct}
                  onComplete={() => setStep(2)}
              />
          )}

          {step === 2 && delivery && (
              <PaymentSection
                  total={totals.total}
                  onPay={pay}
                  onApproved={confirmOrder}
              />
          )}

          {step === CONFIRMATION_STEP && delivery && (
              <ConfirmationSection
                  orderNumber={orderNumber}
                  amountPaid={totals.total}
                  delivery={delivery}
              />
          )}
        </div>
      </main>
  );
}

export default CheckoutForm;