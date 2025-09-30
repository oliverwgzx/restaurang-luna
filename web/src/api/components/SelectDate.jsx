import { useBooking } from "../../context/BookingContext";
import DatePicker from "react-datepicker";
import "react-datepicker/dist/react-datepicker.css";

const TODAY = new Date();

export default function SelectDate({onNext}) {
    const { date, guests, set, clearSlotAndTable } = useBooking();

    function handleSubmit() {
        if (!date || !guests) return;
        onNext();
    }

    // Convert date string to Date object for DatePicker
    const selectedDate = date ? new Date(date) : null;

    const handleDateChange = (newDate) => {
        if (newDate) {
            const dateString = newDate.toISOString().slice(0, 10);
            set('date', dateString);
        }
    };

    return (
        <div className="card shadow-lg border-0 rounded-3">
            <div className="card-header text-white" style={{ background: 'linear-gradient(135deg, #2d5016, #4a7c59)' }}>
                <h3 className="mb-0">
                    <i className="bi bi-calendar-check me-2"></i>
                    Book table
                </h3>
            </div>
            
            <div className="card-body">
                <div className="mb-4">
                    <div className="d-flex align-items-center mb-3">
                        <i className="bi bi-calendar3 text-warning me-2 fs-5"></i>
                        <label className="form-label fw-bold mb-0">
                            choose date
                        </label>
                    </div>
                    <DatePicker
                        selected={selectedDate}
                        onChange={handleDateChange}
                        minDate={TODAY}
                        dateFormat="yyyy-MM-dd"
                        className="form-control form-control-lg shadow-sm w-100"
                        placeholderText="pick a date"
                        required
                        showPopperArrow={false}
                        calendarClassName="luna-calendar"
                    />
                    <div className="form-text">
                        <i className="bi bi-info-circle me-1"></i>
                        Pick a future date for your booking
                    </div>
                </div>

                <div className="mb-4">
                    <div className="d-flex align-items-center mb-3">
                        <i className="bi bi-people-fill text-warning me-2 fs-5"></i>
                        <label className="form-label fw-bold mb-0" htmlFor="guest-count">
                            Guest count
                        </label>
                    </div>
                    <select 
                        id="guest-count"
                        className="form-select form-select-lg shadow-sm" 
                        value={guests} 
                        onChange={e => set('guests', parseInt(e.target.value, 10))}
                    >
                        {Array.from({ length: 8 }, (_, i) => i + 1).map(n => (
                            <option key={n} value={n}>
                                {n} {n === 1 ? 'guest' : 'guests'}
                            </option>
                        ))}
                    </select>
                    <div className="form-text">
                        <i className="bi bi-info-circle me-1"></i>
                        Choose the number of guests in your party
                    </div>
                </div>

                {date && guests && (
                    <div className="alert alert-light border shadow-sm">
                        <div className="d-flex align-items-start">
                            <i className="bi bi-info-circle-fill text-info me-3 fs-5 flex-shrink-0"></i>
                            <div>
                                <strong>Your selection:</strong>
                                <p className="mb-0">
                                    <i className="bi bi-calendar3 me-1"></i>{date} • 
                                    <i className="bi bi-people-fill ms-2 me-1"></i>{guests} {guests === 1 ? 'guest' : 'guests'}
                                </p>
                            </div>
                        </div>
                    </div>
                )}
            </div>

            <div className="card-footer bg-light">
                <button 
                    type="button" 
                    onClick={handleSubmit}
                    className="btn btn-lg w-100 text-white shadow-sm"
                    style={{ background: 'linear-gradient(135deg, #2d5016, #4a7c59)' }}
                    disabled={!date || !guests}
                >
                    <i className="bi bi-search me-2"></i>
                    View available times
                </button>
            </div>

            <style jsx>{`
                .luna-calendar .react-datepicker__day--selected {
                    background: linear-gradient(135deg, #2d5016, #4a7c59);
                    border-radius: 0.3rem;
                }
                .luna-calendar .react-datepicker__day--keyboard-selected {
                    background: #4a7c59;
                }
                .luna-calendar .react-datepicker__header {
                    background-color: #f8f5e1;
                    border-bottom: 1px solid #4a7c59;
                }
            `}</style>
        </div>
    );
}