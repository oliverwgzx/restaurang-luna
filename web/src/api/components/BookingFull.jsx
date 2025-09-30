import { useState } from 'react'
import { useBooking } from '../../context/BookingContext'
import SelectDate  from './SelectDate'
import SelectTimeAndTable from './SelectTimeAndTable.jsx'
import ContactDetails from './ContactDetails'
import Confirmation from './Confirmation'

export default function BookingFull() {
    const {date, slots, slotIndex, guests, tableId, name} = useBooking();
    const [step, setStep] = useState(0);
    const [bookingId, setBookingId] = useState(null);

    if (bookingId) {
        const slot = slots?.[slotIndex];
        const time = slot ? new Date(slot.startAt).toLocaleTimeString([], {hour: '2-digit', minute:'2-digit'}) : '';
        return <Confirmation bookingId={bookingId}
         details = {{date, time, guests, name}}
         onReset={() => window.location.reload()}
        />;
    }

    return (
        <>
       {step === 0 && <SelectDate onNext={() => setStep(1)} />}
       {step === 1 && <SelectTimeAndTable onBack={() => setStep(0)} onNext={() => setStep(2)} />}
       {step === 2 && <ContactDetails onBack={() => setStep(1)} onConfirm={(id) => setBookingId(id)} />} 
        </>
    )
}