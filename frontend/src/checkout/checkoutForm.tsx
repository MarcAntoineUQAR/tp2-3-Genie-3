import { useState } from "react";
import { DELIVERY_MODES } from "../types/checkout";
import type {
  CartItem,
  DeliveryInfo,
  OrderTotals,
  CheckoutFormProps,
} from "../types/checkout";
import DeliverySection from "./DeliverySection";
import SummarySection from "./SummarySection";
import PaymentSection from "./PaymentSection";
import ConfirmationSection from "./confirmationSection";
import "../styles/checkout.css";

const STEPS = ["Livraison", "Récapitulatif", "Paiement", "Confirmation"];
const CONFIRMATION_STEP = 3;

function CheckoutForm({cartItems, savedAddresses, taxRate, onPay}: CheckoutFormProps) {
  const [step, setStep] = useState(0);
  const [items, setItems] = useState<CartItem[]>(cartItems);
  const [delivery, setDelivery] = useState<DeliveryInfo | null>(null);
  const [orderNumber, setOrderNumber] = useState<string | null>(null);

  const subtotal = items.reduce(
    (sum, item) => sum + item.product.price * item.quantity,
    0
  );
  const taxes = subtotal * taxRate;
  const deliveryFee = delivery ? DELIVERY_MODES[delivery.mode].price : 0;
  const totals: OrderTotals = {
    subtotal,
    taxes,
    deliveryFee,
    total: subtotal + taxes + deliveryFee,
  };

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

        {step === 0 && (
          <DeliverySection
            savedAddresses={savedAddresses}
            value={delivery}
            onComplete={(info) => {
              setDelivery(info);
              setStep(1);
            }}
          />
        )}

        {step === 1 && delivery && (
          <SummarySection
            items={items}
            delivery={delivery}
            totals={totals}
            onItemsChange={setItems}
            onComplete={() => setStep(2)}
          />
        )}

        {step === 2 && delivery && (
          <PaymentSection
            total={totals.total}
            onPay={(payment) => onPay(payment, { items, delivery, totals })}
            onApproved={(number) => {
              setOrderNumber(number);
              setStep(CONFIRMATION_STEP);
            }}
          />
        )}

        {step === CONFIRMATION_STEP && delivery && orderNumber && (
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
