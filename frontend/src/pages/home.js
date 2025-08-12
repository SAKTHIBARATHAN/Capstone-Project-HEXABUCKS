import { Link } from "react-router-dom";
 // contains hero gradient, card hover, etc.

const Home = () => {
  const features = [
    {
      title: "Automated Payroll Processing",
      description:
        "Process payroll automatically with accurate tax calculations and direct deposit management.",
    },
    {
      title: "Compliance Management",
      description:
        "Stay compliant with federal, state, and local tax regulations with automatic updates.",
    },
    {
      title: "Employee Self-Service",
      description:
        "Empower employees with access to pay stubs, tax documents, and personal information updates.",
    },
    {
      title: "Time & Attendance Integration",
      description:
        "Seamlessly integrate time tracking with payroll for accurate hour and overtime calculations.",
    },
    {
      title: "Comprehensive Reporting",
      description:
        "Generate detailed payroll reports and analytics to track costs and trends.",
    },
    {
      title: "Secure & Reliable",
      description:
        "Bank-level security with encrypted data storage and regular automated backups.",
    },
  ];

  return (
    <div className="min-vh-100 bg-body">
      {/* Header */}
      <header className="navbar navbar-expand-lg border-bottom bg-white shadow-sm">
        <div className="container">
          <div className="d-flex align-items-center">
            <div className="logo-icon d-flex align-items-center justify-content-center me-2 rounded">
              <span className="fw-bold fs-5 text-white">H</span>
            </div>
            <span className="fs-4 fw-semibold text-dark">Hexabucks</span>
          </div>
          <div className="ms-auto d-flex gap-2">
            <Link to="/login" className="text-decoration-none">
              <button className="btn btn-outline-secondary">Login</button>
            </Link>
            <Link to="/register" className="text-decoration-none">
              <button className="btn btn-primary">Get Started</button>
            </Link>
          </div>
        </div>
      </header>

      <main>
        {/* Hero */}
        <section className="hero-section py-5 text-center text-dark">
          <div className="container">
            <h1 className="display-5 fw-bold mb-3">
              Streamline Your <span className="d-block">Payroll Management</span>
            </h1>
            <p className="lead mb-4">
              Hexabucks simplifies payroll processing with automated calculations,
              compliance management, and seamless employee self-service features.
            </p>
            <div className="d-flex flex-column flex-sm-row justify-content-center gap-3 mb-2">
              <Link to="/register" className="text-decoration-none">
                <button className="btn btn-lg btn-primary px-4">Start Free Trial</button>
              </Link>
              <button className="btn btn-lg btn-outline-primary px-4">
                View Demo
              </button>
            </div>
            <p className="small text-muted">
              No credit card required • 14-day free trial • Cancel anytime
            </p>
          </div>
        </section>

        {/* Features */}
        <section className="py-5 bg-light">
          <div className="container">
            <div className="text-center mb-5">
              <h2 className="fw-bold mb-2">
                Everything You Need for Payroll Management
              </h2>
              <p className="text-muted mx-auto" style={{ maxWidth: "700px" }}>
                Comprehensive payroll solutions designed to save time, reduce errors,
                and keep your business compliant.
              </p>
            </div>
            <div className="row g-4">
              {features.map((feature, idx) => (
                <div key={idx} className="col-12 col-md-6 col-lg-4">
                  <div className="card feature-card h-100 border-1">
                    <div className="card-body">
                      <h5 className="card-title fw-semibold mb-3">
                        {feature.title}
                      </h5>
                      <p className="card-text text-muted">
                        {feature.description}
                      </p>
                    </div>
                  </div>
                </div>
              ))}
            </div>
          </div>
        </section>
      </main>

      {/* Footer */}
      <footer className="pt-5 pb-4">
        <div className="container">
          <div className="row gy-4">
            <div className="col-md-4">
              <div className="d-flex align-items-center mb-2">
                <div className="logo-icon d-flex align-items-center justify-content-center me-2 rounded">
                  <span className="fw-bold small text-white">H</span>
                </div>
                <span className="fs-5 fw-semibold">Hexabucks</span>
              </div>
              <p className="text-muted small">
                Professional payroll management solution for businesses of all sizes.
              </p>
            </div>

            <div className="col-md-8">
              <div className="row">
                <div className="col-6 col-md-4 mb-3">
                  <h6 className="fw-semibold">Product</h6>
                  <ul className="list-unstyled small">
                    <li>
                      <a href="#" className="text-muted text-decoration-none">
                        Features
                      </a>
                    </li>
                    <li>
                      <a href="#" className="text-muted text-decoration-none">
                        Pricing
                      </a>
                    </li>
                    <li>
                      <a href="#" className="text-muted text-decoration-none">
                        Demo
                      </a>
                    </li>
                  </ul>
                </div>
                <div className="col-6 col-md-4 mb-3">
                  <h6 className="fw-semibold">Support</h6>
                  <ul className="list-unstyled small">
                    <li>
                      <a href="#" className="text-muted text-decoration-none">
                        Help Center
                      </a>
                    </li>
                    <li>
                      <a href="#" className="text-muted text-decoration-none">
                        Contact
                      </a>
                    </li>
                    <li>
                      <a href="#" className="text-muted text-decoration-none">
                        Documentation
                      </a>
                    </li>
                  </ul>
                </div>
                <div className="col-6 col-md-4 mb-3">
                  <h6 className="fw-semibold">Company</h6>
                  <ul className="list-unstyled small">
                    <li>
                      <a href="#" className="text-muted text-decoration-none">
                        About
                      </a>
                    </li>
                    <li>
                      <a href="#" className="text-muted text-decoration-none">
                        Privacy
                      </a>
                    </li>
                    <li>
                      <a href="#" className="text-muted text-decoration-none">
                        Terms
                      </a>
                    </li>
                  </ul>
                </div>
              </div>
            </div>
          </div>

          <div className="border-top mt-4 pt-3 text-center">
            <p className="small text-muted mb-0">
              © 2024 Hexabucks. All rights reserved.
            </p>
          </div>
        </div>
      </footer>
    </div>
  );
};

export default Home;
