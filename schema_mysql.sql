-- ============================================================
-- SCHEMA COMPLETO - BASE DE DATOS
-- Motor: MySQL 8.0+
-- Total de tablas: 68
-- Adaptaciones desde PostgreSQL:
--   * UUID        → CHAR(36) + DEFAULT (UUID())
--   * JSONB/JSON  → JSON
--   * GEOGRAPHY   → DECIMAL(10,7) lat + DECIMAL(10,7) lng
--   * INTERVAL    → INT (minutos)
--   * BOOLEAN     → TINYINT(1)
--   * TEXT ilimit → TEXT (MySQL acepta TEXT sin largo)
--   * SERIAL/SEQ  → no aplica, se usa CHAR(36) con UUID()
--   * SMALLINT    → SMALLINT (compatible)
-- ============================================================

SET FOREIGN_KEY_CHECKS = 0;
SET SQL_MODE = 'STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';

-- ============================================================
-- 1. document_category
-- ============================================================
CREATE TABLE document_category (
    id          CHAR(36)     NOT NULL DEFAULT (UUID()),
    name        VARCHAR(50),
    description TEXT,
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 2. documents_status
-- ============================================================
CREATE TABLE documents_status (
    id   CHAR(36) NOT NULL DEFAULT (UUID()),
    name VARCHAR(50),
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 3. vehicles_status
-- ============================================================
CREATE TABLE vehicles_status (
    id          CHAR(36) NOT NULL DEFAULT (UUID()),
    name        VARCHAR(50),
    description TEXT,
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 4. person_status
-- ============================================================
CREATE TABLE person_status (
    id          CHAR(36) NOT NULL DEFAULT (UUID()),
    name        VARCHAR(50),
    description TEXT,
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 5. companies_status
-- ============================================================
CREATE TABLE companies_status (
    id          CHAR(36) NOT NULL DEFAULT (UUID()),
    name        VARCHAR(50),
    description TEXT,
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 6. roles
-- ============================================================
CREATE TABLE roles (
    id          CHAR(36) NOT NULL DEFAULT (UUID()),
    name        VARCHAR(20),
    description TEXT,
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 7. type_load
-- ============================================================
CREATE TABLE type_load (
    id   CHAR(36) NOT NULL DEFAULT (UUID()),
    name VARCHAR(15),
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 8. notification_type
-- ============================================================
CREATE TABLE notification_type (
    id          CHAR(36) NOT NULL DEFAULT (UUID()),
    name        VARCHAR(50),
    description TEXT,
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 9. subscription_type
-- ============================================================
CREATE TABLE subscription_type (
    id          CHAR(36) NOT NULL DEFAULT (UUID()),
    name        VARCHAR(50),
    description TEXT,
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 10. subscription_status
-- ============================================================
CREATE TABLE subscription_status (
    id          CHAR(36) NOT NULL DEFAULT (UUID()),
    name        VARCHAR(50),
    description TEXT,
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 11. transaction_types
-- ============================================================
CREATE TABLE transaction_types (
    id   CHAR(36) NOT NULL DEFAULT (UUID()),
    name VARCHAR(50),
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 12. payment_providers
-- ============================================================
CREATE TABLE payment_providers (
    id   CHAR(36) NOT NULL DEFAULT (UUID()),
    name VARCHAR(100),
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 13. payment_statuses
-- ============================================================
CREATE TABLE payment_statuses (
    id                CHAR(36)       NOT NULL DEFAULT (UUID()),
    name              VARCHAR(50),
    base_credit_price DECIMAL(10,4),
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 14. message_type
-- ============================================================
CREATE TABLE message_type (
    id   CHAR(36) NOT NULL DEFAULT (UUID()),
    name VARCHAR(50),
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 15. status_chat
-- ============================================================
CREATE TABLE status_chat (
    id          CHAR(36) NOT NULL DEFAULT (UUID()),
    description VARCHAR(50),
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 16. assignment_role
-- ============================================================
CREATE TABLE assignment_role (
    id          CHAR(36) NOT NULL DEFAULT (UUID()),
    name        VARCHAR(50),
    description TEXT,
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 17. reason_disputes
-- ============================================================
CREATE TABLE reason_disputes (
    id          CHAR(36) NOT NULL DEFAULT (UUID()),
    name        VARCHAR(50),
    description TEXT,
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 18. disputes_status
-- ============================================================
CREATE TABLE disputes_status (
    id          CHAR(36) NOT NULL DEFAULT (UUID()),
    name        VARCHAR(50),
    description TEXT,
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 19. countries
-- ============================================================
CREATE TABLE countries (
    id         CHAR(36) NOT NULL DEFAULT (UUID()),
    isocode    CHAR(3),
    name       VARCHAR(30),
    phone_code VARCHAR(5),
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 20. type_vehicles
-- ============================================================
CREATE TABLE type_vehicles (
    id          CHAR(36)       NOT NULL DEFAULT (UUID()),
    name        VARCHAR(50),
    capacity_kg DECIMAL(12,2),
    scales      SMALLINT,
    order_num   DECIMAL(14,2),
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 21. type_documents
-- ============================================================
CREATE TABLE type_documents (
    id          CHAR(36) NOT NULL DEFAULT (UUID()),
    name        VARCHAR(50),
    category_id CHAR(36),
    PRIMARY KEY (id),
    CONSTRAINT fk_td_category FOREIGN KEY (category_id) REFERENCES document_category(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 22. stateorregion
-- ============================================================
CREATE TABLE stateorregion (
    id         CHAR(36) NOT NULL DEFAULT (UUID()),
    name       VARCHAR(60),
    country_id CHAR(36),
    PRIMARY KEY (id),
    CONSTRAINT fk_sor_country FOREIGN KEY (country_id) REFERENCES countries(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 23. citiesormunicipalities
-- GEOGRAPHY(Point,4326) → coordenadas lat/lng en DECIMAL
-- ============================================================
CREATE TABLE citiesormunicipalities (
    id              CHAR(36)      NOT NULL DEFAULT (UUID()),
    stateregid      CHAR(36),
    name            VARCHAR(30),
    coordinates_lat DECIMAL(10,7),
    coordinates_lng DECIMAL(10,7),
    PRIMARY KEY (id),
    CONSTRAINT fk_city_state FOREIGN KEY (stateregid) REFERENCES stateorregion(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 24. city_pricing_rules
-- ============================================================
CREATE TABLE city_pricing_rules (
    id                CHAR(36)      NOT NULL DEFAULT (UUID()),
    city_id           CHAR(36),
    base_credit_price DECIMAL(10,4),
    is_active         TINYINT(1)    NOT NULL DEFAULT 1,
    PRIMARY KEY (id),
    CONSTRAINT fk_cpr_city FOREIGN KEY (city_id) REFERENCES citiesormunicipalities(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 25. person_status ya creada (#4), ahora persons
-- ============================================================
CREATE TABLE persons (
    id               CHAR(36)   NOT NULL DEFAULT (UUID()),
    first_name       VARCHAR(50),
    last_name        VARCHAR(50),
    email            VARCHAR(100),
    phone            VARCHAR(20),
    city_id          CHAR(36),
    is_available     TINYINT(1) NOT NULL DEFAULT 1,
    person_status_id CHAR(36),
    PRIMARY KEY (id),
    CONSTRAINT fk_persons_city   FOREIGN KEY (city_id)          REFERENCES citiesormunicipalities(id),
    CONSTRAINT fk_persons_status FOREIGN KEY (person_status_id) REFERENCES person_status(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 26. roles → person_roles
-- ============================================================
CREATE TABLE person_roles (
    role_id   CHAR(36) NOT NULL,
    person_id CHAR(36) NOT NULL,
    PRIMARY KEY (role_id, person_id),
    CONSTRAINT fk_pr_role   FOREIGN KEY (role_id)   REFERENCES roles(id),
    CONSTRAINT fk_pr_person FOREIGN KEY (person_id) REFERENCES persons(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 27. customers
-- ============================================================
CREATE TABLE customers (
    id          CHAR(36)   NOT NULL DEFAULT (UUID()),
    person_id   CHAR(36),
    is_frequent TINYINT(1) NOT NULL DEFAULT 0,
    PRIMARY KEY (id),
    CONSTRAINT fk_cust_person FOREIGN KEY (person_id) REFERENCES persons(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 28. drivers
-- ============================================================
CREATE TABLE drivers (
    id                  CHAR(36) NOT NULL DEFAULT (UUID()),
    person_id           CHAR(36),
    experience_category CHAR(36),
    PRIMARY KEY (id),
    CONSTRAINT fk_drv_person   FOREIGN KEY (person_id)           REFERENCES persons(id),
    CONSTRAINT fk_drv_typeveh  FOREIGN KEY (experience_category) REFERENCES type_vehicles(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 29. ratings
-- ============================================================
CREATE TABLE ratings (
    id           CHAR(36) NOT NULL DEFAULT (UUID()),
    evaluator_id CHAR(36),
    evaluated_id CHAR(36),
    score        SMALLINT,
    comment      TEXT,
    PRIMARY KEY (id),
    CONSTRAINT fk_rat_evaluator FOREIGN KEY (evaluator_id) REFERENCES persons(id),
    CONSTRAINT fk_rat_evaluated FOREIGN KEY (evaluated_id) REFERENCES persons(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 30. vehicles
-- ============================================================
CREATE TABLE vehicles (
    id              CHAR(36)   NOT NULL DEFAULT (UUID()),
    plate           VARCHAR(15),
    type_vehicle_id CHAR(36),
    model           VARCHAR(50),
    brand           VARCHAR(50),
    color           VARCHAR(30),
    year            CHAR(4),
    owner_id        CHAR(36),
    chassis_number  VARCHAR(50),
    is_active       TINYINT(1) NOT NULL DEFAULT 1,
    PRIMARY KEY (id),
    CONSTRAINT fk_veh_type  FOREIGN KEY (type_vehicle_id) REFERENCES type_vehicles(id),
    CONSTRAINT fk_veh_owner FOREIGN KEY (owner_id)        REFERENCES persons(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 31. drivers_vehicles
-- ============================================================
CREATE TABLE drivers_vehicles (
    id          CHAR(36)   NOT NULL DEFAULT (UUID()),
    driver_id   CHAR(36),
    vehicle_id  CHAR(36),
    assigned_at DATETIME   NOT NULL DEFAULT CURRENT_TIMESTAMP,
    is_current  TINYINT(1) NOT NULL DEFAULT 1,
    PRIMARY KEY (id),
    CONSTRAINT fk_dv_driver  FOREIGN KEY (driver_id)  REFERENCES drivers(id),
    CONSTRAINT fk_dv_vehicle FOREIGN KEY (vehicle_id) REFERENCES vehicles(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 32. documents_drivers
-- ============================================================
CREATE TABLE documents_drivers (
    id                 CHAR(36) NOT NULL DEFAULT (UUID()),
    type_document_id   CHAR(36),
    driver_id          CHAR(36),
    document_number    VARCHAR(50),
    file_url           TEXT,
    document_status_id CHAR(36),
    PRIMARY KEY (id),
    CONSTRAINT fk_dd_type   FOREIGN KEY (type_document_id)   REFERENCES type_documents(id),
    CONSTRAINT fk_dd_driver FOREIGN KEY (driver_id)          REFERENCES drivers(id),
    CONSTRAINT fk_dd_status FOREIGN KEY (document_status_id) REFERENCES documents_status(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 33. documents_customers
-- ============================================================
CREATE TABLE documents_customers (
    id                 CHAR(36) NOT NULL DEFAULT (UUID()),
    customer_id        CHAR(36),
    type_document_id   CHAR(36),
    document_number    VARCHAR(50),
    file_url           TEXT,
    document_status_id CHAR(36),
    PRIMARY KEY (id),
    CONSTRAINT fk_dc_customer FOREIGN KEY (customer_id)        REFERENCES customers(id),
    CONSTRAINT fk_dc_type     FOREIGN KEY (type_document_id)   REFERENCES type_documents(id),
    CONSTRAINT fk_dc_status   FOREIGN KEY (document_status_id) REFERENCES documents_status(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 34. documents_vehicles
-- ============================================================
CREATE TABLE documents_vehicles (
    id                 CHAR(36) NOT NULL DEFAULT (UUID()),
    vehicle_id         CHAR(36),
    document_number    VARCHAR(50),
    type_document_id   CHAR(36),
    document_status_id CHAR(36),
    created_at         DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    CONSTRAINT fk_docveh_veh    FOREIGN KEY (vehicle_id)         REFERENCES vehicles(id),
    CONSTRAINT fk_docveh_type   FOREIGN KEY (type_document_id)   REFERENCES type_documents(id),
    CONSTRAINT fk_docveh_status FOREIGN KEY (document_status_id) REFERENCES documents_status(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 35. transport_companies
-- ============================================================
CREATE TABLE transport_companies (
    id                   CHAR(36) NOT NULL DEFAULT (UUID()),
    company_name         VARCHAR(150),
    nit                  VARCHAR(50),
    contact_phone        VARCHAR(20),
    address              TEXT,
    city_id              CHAR(36),
    origin               TEXT,
    legal_representative CHAR(36),
    status_id            CHAR(36),
    PRIMARY KEY (id),
    CONSTRAINT fk_tc_city   FOREIGN KEY (city_id)   REFERENCES citiesormunicipalities(id),
    CONSTRAINT fk_tc_status FOREIGN KEY (status_id) REFERENCES companies_status(id),
    CONSTRAINT fk_tc_legal  FOREIGN KEY (legal_representative) REFERENCES persons(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 36. company_vehicles
-- ============================================================
CREATE TABLE company_vehicles (
    id         CHAR(36)   NOT NULL DEFAULT (UUID()),
    company_id CHAR(36),
    vehicle_id CHAR(36),
    is_active  TINYINT(1) NOT NULL DEFAULT 1,
    PRIMARY KEY (id),
    CONSTRAINT fk_compveh_company FOREIGN KEY (company_id) REFERENCES transport_companies(id),
    CONSTRAINT fk_compveh_vehicle FOREIGN KEY (vehicle_id) REFERENCES vehicles(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 37. person_transport
-- ============================================================
CREATE TABLE person_transport (
    id               CHAR(36)   NOT NULL DEFAULT (UUID()),
    person_id        CHAR(36),
    company_id       CHAR(36),
    relation_type_id CHAR(36),
    is_active        TINYINT(1) NOT NULL DEFAULT 1,
    created_at       DATETIME   NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    CONSTRAINT fk_pt_person  FOREIGN KEY (person_id)  REFERENCES persons(id),
    CONSTRAINT fk_pt_company FOREIGN KEY (company_id) REFERENCES transport_companies(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 38. audit_log
-- JSONB → JSON (MySQL 8+ soporta JSON nativo)
-- ============================================================
CREATE TABLE audit_log (
    id         CHAR(36)     NOT NULL DEFAULT (UUID()),
    user_id    CHAR(36),
    title      VARCHAR(100),
    record_id  CHAR(36),
    old_values JSON,
    new_values JSON,
    ip_address VARCHAR(45),
    user_agent TEXT,
    created_at DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    CONSTRAINT fk_al_user FOREIGN KEY (user_id) REFERENCES persons(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 39. auth_credentials
-- ============================================================
CREATE TABLE auth_credentials (
    id         CHAR(36)   NOT NULL DEFAULT (UUID()),
    person_id  CHAR(36),
    email      VARCHAR(100),
    password   VARCHAR(255),
    created_at DATETIME   NOT NULL DEFAULT CURRENT_TIMESTAMP,
    lock_until DATETIME,
    is_active  TINYINT(1) NOT NULL DEFAULT 1,
    PRIMARY KEY (id),
    CONSTRAINT fk_ac_person FOREIGN KEY (person_id) REFERENCES persons(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 40. auth_sessions
-- ============================================================
CREATE TABLE auth_sessions (
    id            CHAR(36) NOT NULL DEFAULT (UUID()),
    person_id     CHAR(36),
    token         VARCHAR(500),
    refresh_token VARCHAR(500),
    expires_at    DATETIME,
    device_info   TEXT,
    created_at    DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    CONSTRAINT fk_as_person FOREIGN KEY (person_id) REFERENCES persons(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 41. notifications
-- ============================================================
CREATE TABLE notifications (
    id                   CHAR(36)   NOT NULL DEFAULT (UUID()),
    person_id            CHAR(36),
    title                VARCHAR(150),
    notification_type_id CHAR(36),
    message              TEXT,
    is_read              TINYINT(1) NOT NULL DEFAULT 0,
    created_at           DATETIME   NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    CONSTRAINT fk_notif_person FOREIGN KEY (person_id)            REFERENCES persons(id),
    CONSTRAINT fk_notif_type   FOREIGN KEY (notification_type_id) REFERENCES notification_type(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 42. loads
-- GEOGRAPHY(Point,4326) → lat/lng DECIMAL(10,7)
-- ============================================================
CREATE TABLE loads (
    id                     CHAR(36)      NOT NULL DEFAULT (UUID()),
    customer_id            CHAR(36),
    origin_city_id         CHAR(36),
    destination_city_id    CHAR(36),
    origin_coords_lat      DECIMAL(10,7),
    origin_coords_lng      DECIMAL(10,7),
    destination_coords_lat DECIMAL(10,7),
    destination_coords_lng DECIMAL(10,7),
    growing_address        TEXT,
    volume_m3              DECIMAL(10,3),
    weight_kg              DECIMAL(10,3),
    wheat_price            DECIMAL(10,4),
    type_load_id           CHAR(36),
    status_id              CHAR(36),
    created_at             DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    CONSTRAINT fk_load_customer FOREIGN KEY (customer_id)         REFERENCES customers(id),
    CONSTRAINT fk_load_origin   FOREIGN KEY (origin_city_id)      REFERENCES citiesormunicipalities(id),
    CONSTRAINT fk_load_dest     FOREIGN KEY (destination_city_id) REFERENCES citiesormunicipalities(id),
    CONSTRAINT fk_load_type     FOREIGN KEY (type_load_id)        REFERENCES type_load(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 43. load_status_history
-- ============================================================
CREATE TABLE load_status_history (
    id          CHAR(36) NOT NULL DEFAULT (UUID()),
    load_id     CHAR(36),
    name        VARCHAR(50),
    description VARCHAR(50),
    notes       TEXT,
    created_at  DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    CONSTRAINT fk_lsh_load FOREIGN KEY (load_id) REFERENCES loads(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 44. load_actual
-- ============================================================
CREATE TABLE load_actual (
    id      CHAR(36) NOT NULL DEFAULT (UUID()),
    load_id CHAR(36),
    PRIMARY KEY (id),
    CONSTRAINT fk_la_load FOREIGN KEY (load_id) REFERENCES loads(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 45. load_return
-- ============================================================
CREATE TABLE load_return (
    id      CHAR(36) NOT NULL DEFAULT (UUID()),
    load_id CHAR(36),
    PRIMARY KEY (id),
    CONSTRAINT fk_lr_load FOREIGN KEY (load_id) REFERENCES loads(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 46. load_suggestions
-- ============================================================
CREATE TABLE load_suggestions (
    id              CHAR(36)     NOT NULL DEFAULT (UUID()),
    load_id         CHAR(36),
    current_load_id CHAR(36),
    suggestion      TEXT,
    score           DECIMAL(5,2),
    PRIMARY KEY (id),
    CONSTRAINT fk_ls_load         FOREIGN KEY (load_id)         REFERENCES loads(id),
    CONSTRAINT fk_ls_current_load FOREIGN KEY (current_load_id) REFERENCES loads(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 47. load_images
-- ============================================================
CREATE TABLE load_images (
    id          CHAR(36)     NOT NULL DEFAULT (UUID()),
    load_id     CHAR(36),
    image_url   TEXT,
    description VARCHAR(100),
    PRIMARY KEY (id),
    CONSTRAINT fk_li_load FOREIGN KEY (load_id) REFERENCES loads(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 48. load_drivers
-- ============================================================
CREATE TABLE load_drivers (
    id                  CHAR(36) NOT NULL DEFAULT (UUID()),
    load_id             CHAR(36),
    driver_id           CHAR(36),
    assign_date         DATETIME,
    unassign_date       DATETIME,
    reassignment_reason TEXT,
    PRIMARY KEY (id),
    CONSTRAINT fk_ld_load   FOREIGN KEY (load_id)   REFERENCES loads(id),
    CONSTRAINT fk_ld_driver FOREIGN KEY (driver_id) REFERENCES drivers(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 49. trips
-- ============================================================
CREATE TABLE trips (
    id              CHAR(36)   NOT NULL DEFAULT (UUID()),
    load_id         CHAR(36),
    driver_id       CHAR(36),
    manifest_number VARCHAR(50),
    tracking_issue  VARCHAR(100),
    status_id       CHAR(36),
    is_active       TINYINT(1) NOT NULL DEFAULT 1,
    start_time      DATETIME,
    end_time        DATETIME,
    created_at      DATETIME   NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    CONSTRAINT fk_trip_load   FOREIGN KEY (load_id)   REFERENCES loads(id),
    CONSTRAINT fk_trip_driver FOREIGN KEY (driver_id) REFERENCES drivers(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 50. trip_status_history
-- GEOGRAPHY(Point,4326) → lat/lng DECIMAL(10,7)
-- ============================================================
CREATE TABLE trip_status_history (
    id           CHAR(36) NOT NULL DEFAULT (UUID()),
    trip_id      CHAR(36),
    name         VARCHAR(50),
    location_lat DECIMAL(10,7),
    location_lng DECIMAL(10,7),
    created_at   DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    CONSTRAINT fk_tsh_trip FOREIGN KEY (trip_id) REFERENCES trips(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 51. travel_scale
-- ============================================================
CREATE TABLE travel_scale (
    id                CHAR(36)  NOT NULL DEFAULT (UUID()),
    trip_id           CHAR(36),
    name              CHAR(36),
    order_num         SMALLINT,
    arrival_estimated DATETIME,
    arrival_actual    DATETIME,
    PRIMARY KEY (id),
    CONSTRAINT fk_ts_trip FOREIGN KEY (trip_id) REFERENCES trips(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 52. trip_assignments
-- ============================================================
CREATE TABLE trip_assignments (
    id                 CHAR(36)   NOT NULL DEFAULT (UUID()),
    load_id            CHAR(36),
    driver_id          CHAR(36),
    assignment_role_id CHAR(36),
    is_active          TINYINT(1) NOT NULL DEFAULT 1,
    description        TEXT,
    PRIMARY KEY (id),
    CONSTRAINT fk_ta_load   FOREIGN KEY (load_id)            REFERENCES loads(id),
    CONSTRAINT fk_ta_driver FOREIGN KEY (driver_id)          REFERENCES drivers(id),
    CONSTRAINT fk_ta_role   FOREIGN KEY (assignment_role_id) REFERENCES assignment_role(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 53. price_history
-- ============================================================
CREATE TABLE price_history (
    id                  CHAR(36)      NOT NULL DEFAULT (UUID()),
    origin_city_id      CHAR(36),
    destination_city_id CHAR(36),
    type_load_id        CHAR(36),
    min_price           DECIMAL(18,4),
    max_price           DECIMAL(18,4),
    average_price       DECIMAL(18,4),
    reference_price     DECIMAL(18,4),
    reference_date      DATE,
    PRIMARY KEY (id),
    CONSTRAINT fk_ph_origin FOREIGN KEY (origin_city_id)      REFERENCES citiesormunicipalities(id),
    CONSTRAINT fk_ph_dest   FOREIGN KEY (destination_city_id) REFERENCES citiesormunicipalities(id),
    CONSTRAINT fk_ph_type   FOREIGN KEY (type_load_id)        REFERENCES type_load(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 54. plans
-- ============================================================
CREATE TABLE plans (
    id            CHAR(36)      NOT NULL DEFAULT (UUID()),
    name          VARCHAR(100),
    credit_amount DECIMAL(18,4),
    price         DECIMAL(10,4),
    is_current    TINYINT(1)    NOT NULL DEFAULT 0,
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 55. payments  (se crea antes de person_plans que la referencia)
-- ============================================================
CREATE TABLE payments (
    id                  CHAR(36)      NOT NULL DEFAULT (UUID()),
    load_id             CHAR(36),
    payment_type_id     CHAR(36),
    payment_provider_id CHAR(36),
    status_id           CHAR(36),
    subtotal            DECIMAL(18,4),
    tax                 DECIMAL(18,4),
    total               DECIMAL(18,4),
    amount_money        DECIMAL(18,4),
    created_at          DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    CONSTRAINT fk_pay_load     FOREIGN KEY (load_id)             REFERENCES loads(id),
    CONSTRAINT fk_pay_provider FOREIGN KEY (payment_provider_id) REFERENCES payment_providers(id),
    CONSTRAINT fk_pay_status   FOREIGN KEY (status_id)           REFERENCES payment_statuses(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 56. person_plans
-- ============================================================
CREATE TABLE person_plans (
    id                     CHAR(36)      NOT NULL DEFAULT (UUID()),
    person_id              CHAR(36),
    plan_id                CHAR(36),
    payment_id             CHAR(36),
    balance                DECIMAL(12,4),
    unit_price_at_purchase DECIMAL(12,4),
    PRIMARY KEY (id),
    CONSTRAINT fk_pp_person  FOREIGN KEY (person_id)  REFERENCES persons(id),
    CONSTRAINT fk_pp_plan    FOREIGN KEY (plan_id)    REFERENCES plans(id),
    CONSTRAINT fk_pp_payment FOREIGN KEY (payment_id) REFERENCES payments(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 57. subscriptions
-- ============================================================
CREATE TABLE subscriptions (
    id                   CHAR(36)   NOT NULL DEFAULT (UUID()),
    person_id            CHAR(36),
    subscription_type_id CHAR(36),
    company_id           CHAR(36),
    start_date           DATETIME,
    end_date             DATETIME,
    auto_renew           TINYINT(1) NOT NULL DEFAULT 0,
    PRIMARY KEY (id),
    CONSTRAINT fk_sub_person  FOREIGN KEY (person_id)            REFERENCES persons(id),
    CONSTRAINT fk_sub_type    FOREIGN KEY (subscription_type_id) REFERENCES subscription_type(id),
    CONSTRAINT fk_sub_company FOREIGN KEY (company_id)           REFERENCES transport_companies(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 58. credit_wallet
-- ============================================================
CREATE TABLE credit_wallet (
    id          CHAR(36)      NOT NULL DEFAULT (UUID()),
    person_id   CHAR(36),
    company_id  CHAR(36),
    balance     DECIMAL(18,4),
    last_update DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    CONSTRAINT fk_cw_person  FOREIGN KEY (person_id)  REFERENCES persons(id),
    CONSTRAINT fk_cw_company FOREIGN KEY (company_id) REFERENCES transport_companies(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 59. credit_transactions
-- ============================================================
CREATE TABLE credit_transactions (
    id                  CHAR(36)      NOT NULL DEFAULT (UUID()),
    wallet_id           CHAR(36),
    transaction_type_id CHAR(36),
    amount              DECIMAL(18,4),
    balance_after       DECIMAL(18,4),
    reference_id        CHAR(36),
    description         TEXT,
    created_at          DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    CONSTRAINT fk_ct_wallet FOREIGN KEY (wallet_id)           REFERENCES credit_wallet(id),
    CONSTRAINT fk_ct_type   FOREIGN KEY (transaction_type_id) REFERENCES transaction_types(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 60. disputes
-- ============================================================
CREATE TABLE disputes (
    id                CHAR(36) NOT NULL DEFAULT (UUID()),
    load_id           CHAR(36),
    reason_dispute_id CHAR(36),
    dispute_status_id CHAR(36),
    description       TEXT,
    created_at        DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    CONSTRAINT fk_disp_load   FOREIGN KEY (load_id)           REFERENCES loads(id),
    CONSTRAINT fk_disp_reason FOREIGN KEY (reason_dispute_id) REFERENCES reason_disputes(id),
    CONSTRAINT fk_disp_status FOREIGN KEY (dispute_status_id) REFERENCES disputes_status(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 61. bids
-- INTERVAL → INT (minutos)
-- ============================================================
CREATE TABLE bids (
    id                CHAR(36)      NOT NULL DEFAULT (UUID()),
    load_id           CHAR(36),
    vehicle_id        CHAR(36),
    amount            DECIMAL(18,4),
    eta_to_pickup_min INT,                  -- minutos (reemplaza INTERVAL de Postgres)
    status_date       DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    created_at        DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    CONSTRAINT fk_bid_load    FOREIGN KEY (load_id)   REFERENCES loads(id),
    CONSTRAINT fk_bid_vehicle FOREIGN KEY (vehicle_id) REFERENCES vehicles(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 62. driver_bids
-- ============================================================
CREATE TABLE driver_bids (
    id        CHAR(36) NOT NULL DEFAULT (UUID()),
    bid_id    CHAR(36),
    driver_id CHAR(36),
    PRIMARY KEY (id),
    CONSTRAINT fk_db_bid    FOREIGN KEY (bid_id)    REFERENCES bids(id),
    CONSTRAINT fk_db_driver FOREIGN KEY (driver_id) REFERENCES drivers(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 63. chat_rooms
-- ============================================================
CREATE TABLE chat_rooms (
    id         CHAR(36) NOT NULL DEFAULT (UUID()),
    load_id    CHAR(36),
    last_uid   CHAR(36),
    status_id  CHAR(36),
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    CONSTRAINT fk_cr_load   FOREIGN KEY (load_id)   REFERENCES loads(id),
    CONSTRAINT fk_cr_status FOREIGN KEY (status_id) REFERENCES status_chat(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 64. chat_participants
-- ============================================================
CREATE TABLE chat_participants (
    id           CHAR(36) NOT NULL DEFAULT (UUID()),
    chat_room_id CHAR(36),
    person_id    CHAR(36),
    PRIMARY KEY (id),
    CONSTRAINT fk_cp_room   FOREIGN KEY (chat_room_id) REFERENCES chat_rooms(id),
    CONSTRAINT fk_cp_person FOREIGN KEY (person_id)    REFERENCES persons(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 65. chat_messages
-- ============================================================
CREATE TABLE chat_messages (
    id              CHAR(36)   NOT NULL DEFAULT (UUID()),
    chat_room_id    CHAR(36),
    sender_id       CHAR(36),
    message_type_id CHAR(36),
    message_content TEXT,
    is_read         TINYINT(1) NOT NULL DEFAULT 0,
    created_at      DATETIME   NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    CONSTRAINT fk_cm_room    FOREIGN KEY (chat_room_id)    REFERENCES chat_rooms(id),
    CONSTRAINT fk_cm_sender  FOREIGN KEY (sender_id)       REFERENCES persons(id),
    CONSTRAINT fk_cm_msgtype FOREIGN KEY (message_type_id) REFERENCES message_type(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 66. conductor_documents
-- ============================================================
CREATE TABLE conductor_documents (
    id            CHAR(36) NOT NULL DEFAULT (UUID()),
    driver_id     CHAR(36),
    document_type VARCHAR(50),
    file_url      TEXT,
    created_at    DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    CONSTRAINT fk_conddoc_driver FOREIGN KEY (driver_id) REFERENCES drivers(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 67. document_required_vehicle
-- ============================================================
CREATE TABLE document_required_vehicle (
    id               CHAR(36)   NOT NULL DEFAULT (UUID()),
    type_vehicle_id  CHAR(36),
    type_document_id CHAR(36),
    is_required      TINYINT(1) NOT NULL DEFAULT 1,
    PRIMARY KEY (id),
    CONSTRAINT fk_drv_typeveh2 FOREIGN KEY (type_vehicle_id)  REFERENCES type_vehicles(id),
    CONSTRAINT fk_drv_typedoc  FOREIGN KEY (type_document_id) REFERENCES type_documents(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 68. vehicles_status_log
-- ============================================================
CREATE TABLE vehicles_status_log (
    id         CHAR(36) NOT NULL DEFAULT (UUID()),
    vehicle_id CHAR(36),
    status_id  CHAR(36),
    changed_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    changed_by CHAR(36),
    PRIMARY KEY (id),
    CONSTRAINT fk_vsl_vehicle FOREIGN KEY (vehicle_id) REFERENCES vehicles(id),
    CONSTRAINT fk_vsl_status  FOREIGN KEY (status_id)  REFERENCES vehicles_status(id),
    CONSTRAINT fk_vsl_person  FOREIGN KEY (changed_by) REFERENCES persons(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
SET FOREIGN_KEY_CHECKS = 1;
-- ============================================================
-- FIN DEL SCRIPT
-- Total tablas creadas: 68
-- Compatibilidad: MySQL 8.0+
-- ============================================================
