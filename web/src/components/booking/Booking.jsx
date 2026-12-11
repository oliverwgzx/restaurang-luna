import { useEffect, useRef, useState } from 'react'
import { useBooking } from '../../context/useBooking'
import StepIndicator from './StepIndicator'
import SelectDate from './SelectDate'
import SelectTimeAndTable from './SelectTimeAndTable'
import ContactDetails from './ContactDetails'
import Confirmation from './Confirmation'

const steps = ['Datum & gäster', 'Tid & bord', 'Kontakt', 'Bekräftelse']
const headings = ['När vill du komma?', 'Välj tid och bord', 'Vem bokar vi för?', 'Välkommen till Luna']

export default function Booking() {
  const { reset } = useBooking()
  const [step, setStep] = useState(0)
  const [bookingId, setBookingId] = useState(null)
  const headingRef = useRef(null)
  const previousStep = useRef(step)

  // Screen readers and keyboard users need focus to follow the new step.
  useEffect(() => {
    if (previousStep.current === step) return
    previousStep.current = step
    headingRef.current?.focus()
  }, [step])

  return (
    <section id="boka" aria-label="Boka bord" className="px-6 py-24 md:py-32">
      <div className="mx-auto max-w-3xl">
        <StepIndicator steps={steps} current={step} />
        <h2
          ref={headingRef}
          tabIndex={-1}
          className="mt-10 scroll-mt-32 font-display text-4xl font-light outline-none md:mt-16 md:text-5xl"
        >
          {headings[step]}
        </h2>
        <div className="mt-6 h-px w-16 bg-brass" />
        <div key={step} className="mt-12 min-h-80 animate-fade motion-reduce:animate-none">
          {step === 0 && <SelectDate onNext={() => setStep(1)} />}
          {step === 1 && <SelectTimeAndTable onBack={() => setStep(0)} onNext={() => setStep(2)} />}
          {step === 2 && (
            <ContactDetails
              onBack={() => setStep(1)}
              onConfirm={(id) => {
                setBookingId(id)
                setStep(3)
              }}
            />
          )}
          {step === 3 && (
            <Confirmation
              bookingId={bookingId}
              onReset={() => {
                reset()
                setStep(0)
              }}
            />
          )}
        </div>
      </div>
    </section>
  )
}
