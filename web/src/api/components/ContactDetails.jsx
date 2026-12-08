import { useState } from 'react';
import { useBooking } from '../../context/BookingContext';
import { createBooking } from '../bookingApi';

export default function ContactDetails({ onBack, onConfirm }) {
    const { name, email, phone, notes, set, toPayload } = useBooking();
    const [busy, setBusy] = useState(false);
    const [error, setError] = useState(null);

    async function submit() {
        const payLoad = toPayload();
        if (!payLoad) {
            setError('Please fill in all required fields'); 
            return; 
        }

        try {
            setBusy(true); 
            setError(null);
            const result = await createBooking(payLoad);
            onConfirm(result.bookingId);
        } catch (e) {
            setError(e.message || 'Failed to create booking. Please try again.');
        } finally {
            setBusy(false);
        }
    }

    return (
        <div className="card shadow-lg border-0 rounded-3">
            <div className="card-header text-white" style={{ background: 'linear-gradient(135deg, #2d5016, #4a7c59)' }}>
                <h3 className="mb-0">
                    <i className="bi bi-person-circle me-2"></i>
                    Contact Details
                </h3>
            </div>
            
            <div className="card-body">
                {error && (
                    <div className="alert alert-danger border-danger shadow-sm mb-4">
                        <div className="d-flex align-items-start">
                            <i className="bi bi-exclamation-triangle-fill text-danger me-3 fs-4 flex-shrink-0"></i>
                            <div>
                                <strong>Error</strong>
                                <p className="mb-0">{error}</p>
                            </div>
                        </div>
                    </div>
                )}

                <div className="mb-4">
                    <div className="d-flex align-items-center mb-3">
                        <i className="bi bi-person-fill text-warning me-2 fs-5"></i>
                        <label className="form-label fw-bold mb-0" htmlFor="customer-name">
                            Name <span className="text-danger">*</span>
                        </label>
                    </div>
                    <input 
                        id="customer-name"
                        type="text"
                        className="form-control form-control-lg shadow-sm" 
                        value={name}  
                        onChange={(e) => set('name', e.target.value)}  
                        placeholder="Your name" 
                        required 
                    />
                    <div className="form-text">
                        <i className="bi bi-info-circle me-1"></i>
                        Required field
                    </div>
                </div>

                <div className="mb-4">
                    <div className="d-flex align-items-center mb-3">
                        <i className="bi bi-telephone-fill text-warning me-2 fs-5"></i>
                        <label className="form-label fw-bold mb-0" htmlFor="customer-phone">
                            Phone Number
                        </label>
                    </div>
                    <input 
                        id="customer-phone"
                        type="tel"
                        className="form-control form-control-lg shadow-sm" 
                        value={phone} 
                        onChange={(e) => set('phone', e.target.value)}  
                        placeholder="076 123-4567" 
                    />
                    <div className="form-text">
                        <i className="bi bi-info-circle me-1"></i>
                        Optional - for SMS confirmation
                    </div>
                </div>

                <div className="mb-4">
                    <div className="d-flex align-items-center mb-3">
                        <i className="bi bi-envelope-fill text-warning me-2 fs-5"></i>
                        <label className="form-label fw-bold mb-0" htmlFor="customer-email">
                            Email Address
                        </label>
                    </div>
                    <input 
                        id="customer-email"
                        type="email"
                        className="form-control form-control-lg shadow-sm" 
                        value={email} 
                        onChange={(e) => set('email', e.target.value)}  
                        placeholder="your@email.com" 
                    />
                    <div className="form-text">
                        <i className="bi bi-info-circle me-1"></i>
                        Optional - for booking confirmation
                    </div>
                </div>

                <div className="mb-4">
                    <div className="d-flex align-items-center mb-3">
                        <i className="bi bi-chat-dots-fill text-warning me-2 fs-5"></i>
                        <label className="form-label fw-bold mb-0" htmlFor="customer-notes">
                            Special Requests
                        </label>
                    </div>
                    <textarea 
                        id="customer-notes"
                        className="form-control shadow-sm" 
                        rows="4"
                        value={notes} 
                        onChange={(e) => set('notes', e.target.value)} 
                        placeholder="Allergies, high chair, celebration, etc..." 
                    />
                    <div className="form-text">
                        <i className="bi bi-info-circle me-1"></i>
                        Optional - let us know about special needs
                    </div>
                </div>

                {busy && (
                    <div className="alert alert-info border-info shadow-sm">
                        <div className="d-flex align-items-center">
                            <div className="spinner-border spinner-border-sm text-info me-3 flex-shrink-0"></div>
                            <div>
                                <strong>Processing...</strong>
                                <p className="mb-0 small">Creating your booking</p>
                            </div>
                        </div>
                    </div>
                )}
            </div>

            <div className="card-footer bg-light">
                <div className="d-flex justify-content-between gap-2">
                    <button 
                        type="button"
                        className="btn btn-outline-secondary btn-lg" 
                        onClick={onBack}
                        disabled={busy}
                    >
                        <i className="bi bi-arrow-left me-2"></i>
                        Back
                    </button>
                    <button 
                        type="button"
                        className="btn btn-lg text-white shadow-sm" 
                        style={{ background: 'linear-gradient(135deg, #2d5016, #4a7c59)' }}
                        onClick={submit} 
                        disabled={busy || !name}
                    >
                        {busy ? (
                            <>
                                <span className="spinner-border spinner-border-sm me-2"></span>
                                Sending...
                            </>
                        ) : (
                            <>
                                <i className="bi bi-check-circle me-2"></i>
                                Complete Booking
                            </>
                        )}
                    </button>
                </div>
            </div>
        </div>
    );
}