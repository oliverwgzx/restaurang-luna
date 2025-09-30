export default function Confirmation({ bookingId, details, onReset }) {
    return (
        <div className="container mt-4">
            <div className="row justify-content-center">
                <div className="col-12 col-md-8 col-lg-6">
                    <div className="card shadow-lg border-0 rounded-3">
                        <div className="card-header text-white" style={{ background: 'linear-gradient(135deg, #2d5016, #4a7c59)' }}>
                            <h3 className="mb-0">
                                <i className="bi bi-check-circle-fill me-2"></i>
                                Booking Confirmed!
                            </h3>
                        </div>
                        <div className="card-body">
                            <div className="alert alert-success border-success shadow-sm mb-4">
                                <div className="d-flex align-items-start">
                                    <i className="bi bi-check-circle-fill text-success me-3 fs-4 flex-shrink-0"></i>
                                    <div>
                                        <h6 className="alert-heading mb-1">Success!</h6>
                                        <p className="mb-0">Your booking has been confirmed. A confirmation has been sent to your email.</p>
                                    </div>
                                </div>
                            </div>

                            <div className="card border border-light bg-light mb-4">
                                <div className="card-body">
                                    <div className="row g-3">
                                        <div className="col-12">
                                            <div className="d-flex align-items-center mb-2">
                                                <i className="bi bi-hash text-warning me-2"></i>
                                                <span className="text-muted small">Booking ID</span>
                                            </div>
                                            <h5 className="fw-bold text-dark mb-3">{bookingId}</h5>
                                        </div>

                                        <div className="col-12 col-sm-6">
                                            <div className="d-flex align-items-center mb-2">
                                                <i className="bi bi-calendar3 me-2" style={{ color: '#4a7c59' }}></i>
                                                <span className="text-muted small">Date</span>
                                            </div>
                                            <p className="fw-semibold text-dark mb-0">{details.date}</p>
                                        </div>

                                        <div className="col-12 col-sm-6">
                                            <div className="d-flex align-items-center mb-2">
                                                <i className="bi bi-clock me-2" style={{ color: '#4a7c59' }}></i>
                                                <span className="text-muted small">Time</span>
                                            </div>
                                            <p className="fw-semibold text-dark mb-0">{details.time}</p>
                                        </div>

                                        <div className="col-12">
                                            <div className="d-flex align-items-center mb-2">
                                                <i className="bi bi-people-fill text-success me-2"></i>
                                                <span className="text-muted small">Number of Guests</span>
                                            </div>
                                            <span className="badge bg-success fs-6">{details.guests}</span>
                                        </div>

                                        <div className="col-12">
                                            <div className="d-flex align-items-center mb-2">
                                                <i className="bi bi-person-fill me-2" style={{ color: '#4a7c59' }}></i>
                                                <span className="text-muted small">Customer Details</span>
                                            </div>
                                            <p className="fw-semibold text-dark mb-1">{details.name}</p>
                                            <p className="text-muted mb-1">
                                                <i className="bi bi-envelope me-1"></i>{details.email}
                                            </p>
                                            <p className="text-muted mb-0">
                                                <i className="bi bi-telephone me-1"></i>{details.phone}
                                            </p>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div className="card-footer bg-light">
                            <button 
                                onClick={onReset} 
                                className="btn btn-lg w-100 text-white"
                                style={{ background: 'linear-gradient(135deg, #2d5016, #4a7c59)' }}>
                                <i className="bi bi-plus-circle me-2"></i>
                                Create New Booking
                            </button>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    );
}