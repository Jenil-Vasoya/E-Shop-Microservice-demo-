-- Enable uuid-ossp extension for UUID generation
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";

-- Create Schemas
CREATE SCHEMA IF NOT EXISTS identity;
CREATE SCHEMA IF NOT EXISTS catalog;
CREATE SCHEMA IF NOT EXISTS cart;
CREATE SCHEMA IF NOT EXISTS ordering;
CREATE SCHEMA IF NOT EXISTS payment;
CREATE SCHEMA IF NOT EXISTS notification;
CREATE SCHEMA IF NOT EXISTS delivery;

-- ============================================================================
-- IDENTITY SCHEMA
-- ============================================================================

CREATE TABLE identity.users (
    id uuid NOT NULL DEFAULT gen_random_uuid(),
    email varchar(255) NOT NULL,
    password_hash varchar(500) NOT NULL,
    first_name varchar(100) NOT NULL,
    last_name varchar(100) NOT NULL,
    role varchar(50) NOT NULL DEFAULT 'User',
    is_active boolean NOT NULL DEFAULT TRUE,
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT "PK_users" PRIMARY KEY (id)
);

CREATE UNIQUE INDEX idx_users_email ON identity.users (email);

CREATE TABLE identity.refresh_tokens (
    id uuid NOT NULL DEFAULT gen_random_uuid(),
    user_id uuid NOT NULL,
    token varchar(500) NOT NULL,
    expires_at timestamptz NOT NULL,
    is_revoked boolean NOT NULL DEFAULT FALSE,
    created_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT "PK_refresh_tokens" PRIMARY KEY (id),
    CONSTRAINT fk_users FOREIGN KEY (user_id) REFERENCES identity.users (id) ON DELETE CASCADE
);

CREATE UNIQUE INDEX idx_refresh_tokens_token ON identity.refresh_tokens (token);
CREATE INDEX idx_refresh_tokens_user_id ON identity.refresh_tokens (user_id);

-- ============================================================================
-- CATALOG SCHEMA
-- ============================================================================

CREATE TABLE catalog.categories (
    id uuid NOT NULL DEFAULT gen_random_uuid(),
    name varchar(200) NOT NULL,
    description text NULL,
    created_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT "PK_categories" PRIMARY KEY (id)
);

CREATE UNIQUE INDEX idx_categories_name ON catalog.categories (name);

CREATE TABLE catalog.products (
    id uuid NOT NULL DEFAULT gen_random_uuid(),
    category_id uuid NOT NULL,
    name varchar(500) NOT NULL,
    description text NULL,
    sku varchar(100) NOT NULL,
    price decimal(18,2) NOT NULL,
    stock_quantity int NOT NULL DEFAULT 0,
    image_url varchar(1000) NULL,
    is_active boolean NOT NULL DEFAULT TRUE,
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT "PK_products" PRIMARY KEY (id),
    CONSTRAINT fk_categories FOREIGN KEY (category_id) REFERENCES catalog.categories (id) ON DELETE CASCADE
);

CREATE UNIQUE INDEX idx_products_sku ON catalog.products (sku);
CREATE INDEX idx_products_category_id ON catalog.products (category_id);
CREATE INDEX idx_products_is_active ON catalog.products (is_active);
CREATE INDEX idx_products_name ON catalog.products (name);

-- ============================================================================
-- CART SCHEMA
-- ============================================================================

CREATE TABLE cart.carts (
    id uuid NOT NULL DEFAULT gen_random_uuid(),
    user_id uuid NOT NULL,
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT "PK_carts" PRIMARY KEY (id)
);

CREATE UNIQUE INDEX idx_carts_user_id ON cart.carts (user_id);

CREATE TABLE cart.cart_items (
    id uuid NOT NULL DEFAULT gen_random_uuid(),
    cart_id uuid NOT NULL,
    product_id uuid NOT NULL,
    product_name varchar(500) NOT NULL,
    unit_price decimal(18,2) NOT NULL,
    quantity int NOT NULL,
    image_url varchar(1000) NULL,
    added_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT "PK_cart_items" PRIMARY KEY (id),
    CONSTRAINT fk_carts FOREIGN KEY (cart_id) REFERENCES cart.carts (id) ON DELETE CASCADE
);

CREATE UNIQUE INDEX uq_cart_product ON cart.cart_items (cart_id, product_id);
CREATE INDEX idx_cart_items_cart_id ON cart.cart_items (cart_id);

-- ============================================================================
-- ORDERING SCHEMA
-- ============================================================================

CREATE TABLE ordering.orders (
    id uuid NOT NULL DEFAULT gen_random_uuid(),
    user_id uuid NOT NULL,
    order_date timestamptz NOT NULL DEFAULT now(),
    status int NOT NULL,
    total_amount decimal(18,2) NOT NULL,
    shipping_address varchar(500) NOT NULL,
    billing_address varchar(500) NOT NULL,
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT "PK_orders" PRIMARY KEY (id)
);

CREATE INDEX idx_orders_user_id ON ordering.orders (user_id);

CREATE TABLE ordering.order_items (
    id uuid NOT NULL DEFAULT gen_random_uuid(),
    order_id uuid NOT NULL,
    product_id uuid NOT NULL,
    product_name varchar(500) NOT NULL,
    quantity int NOT NULL,
    unit_price decimal(18,2) NOT NULL,
    CONSTRAINT "PK_order_items" PRIMARY KEY (id),
    CONSTRAINT fk_orders FOREIGN KEY (order_id) REFERENCES ordering.orders (id) ON DELETE CASCADE
);

CREATE INDEX idx_order_items_order_id ON ordering.order_items (order_id);

-- ============================================================================
-- PAYMENT SCHEMA
-- ============================================================================

CREATE TABLE payment.payments (
    id uuid NOT NULL DEFAULT gen_random_uuid(),
    order_id uuid NOT NULL,
    amount decimal(18,2) NOT NULL,
    status int NOT NULL,
    payment_method varchar(100) NOT NULL,
    transaction_id varchar(100) NOT NULL,
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT "PK_payments" PRIMARY KEY (id)
);

CREATE UNIQUE INDEX idx_payments_order_id ON payment.payments (order_id);
CREATE UNIQUE INDEX idx_payments_transaction_id ON payment.payments (transaction_id);

-- ============================================================================
-- NOTIFICATION SCHEMA
-- ============================================================================

CREATE TABLE notification.notification_logs (
    id uuid NOT NULL DEFAULT gen_random_uuid(),
    user_id uuid NOT NULL,
    type varchar(100) NOT NULL,
    message text NOT NULL,
    recipient varchar(250) NOT NULL,
    sent_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT "PK_notification_logs" PRIMARY KEY (id)
);

CREATE INDEX idx_notification_logs_user_id ON notification.notification_logs (user_id);

-- ============================================================================
-- DELIVERY SCHEMA
-- ============================================================================

CREATE TABLE delivery.deliveries (
    id uuid NOT NULL DEFAULT gen_random_uuid(),
    order_id uuid NOT NULL,
    recipient_name varchar(150) NOT NULL,
    shipping_address varchar(500) NOT NULL,
    status int NOT NULL,
    estimated_delivery_time timestamptz NOT NULL,
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT "PK_deliveries" PRIMARY KEY (id)
);

CREATE UNIQUE INDEX idx_deliveries_order_id ON delivery.deliveries (order_id);

-- ============================================================================
-- SEED DATA
-- ============================================================================

-- Seed Identity Users (Password: Password123!)
INSERT INTO identity.users (id, email, password_hash, first_name, last_name, role, is_active)
VALUES 
('99999999-9999-9999-9999-999999999999', 'admin@ecommerce.com', '$2a$11$qR3J2s6lHh9wV6B4Jv7cLeH.v4L2yE5q5i7O8e8o3n8xR6vR6w9uK', 'Admin', 'User', 'Admin', true)
ON CONFLICT (email) DO NOTHING;

INSERT INTO identity.users (id, email, password_hash, first_name, last_name, role, is_active)
VALUES 
('88888888-8888-8888-8888-888888888888', 'user@ecommerce.com', '$2a$11$qR3J2s6lHh9wV6B4Jv7cLeH.v4L2yE5q5i7O8e8o3n8xR6vR6w9uK', 'Standard', 'User', 'User', true)
ON CONFLICT (email) DO NOTHING;

-- Seed Catalog Categories
INSERT INTO catalog.categories (id, name, description)
VALUES 
('11111111-1111-1111-1111-111111111111', 'Electronics', 'Smartphones, laptops, and gadgets')
ON CONFLICT (name) DO NOTHING;

INSERT INTO catalog.categories (id, name, description)
VALUES 
('22222222-2222-2222-2222-222222222222', 'Fashion', 'Apparel, shoes, and accessories')
ON CONFLICT (name) DO NOTHING;

INSERT INTO catalog.categories (id, name, description)
VALUES 
('33333333-3333-3333-3333-333333333333', 'Home & Kitchen', 'Appliances and home decor')
ON CONFLICT (name) DO NOTHING;

-- Seed Catalog Products
INSERT INTO catalog.products (id, category_id, name, description, sku, price, stock_quantity, image_url, is_active)
VALUES 
('aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa', '11111111-1111-1111-1111-111111111111', 'Premium Smartphone', 'Flagship smartphone with outstanding camera', 'PHN-001', 999.99, 50, 'https://example.com/smartphone.jpg', true)
ON CONFLICT (sku) DO NOTHING;

INSERT INTO catalog.products (id, category_id, name, description, sku, price, stock_quantity, image_url, is_active)
VALUES 
('bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb', '11111111-1111-1111-1111-111111111111', 'Pro Laptop', 'High performance laptop for developers', 'LAP-001', 1499.99, 30, 'https://example.com/laptop.jpg', true)
ON CONFLICT (sku) DO NOTHING;

INSERT INTO catalog.products (id, category_id, name, description, sku, price, stock_quantity, image_url, is_active)
VALUES 
('cccccccc-cccc-cccc-cccc-cccccccccccc', '22222222-2222-2222-2222-222222222222', 'Classic Cotton T-Shirt', 'Comfortable 100% cotton casual wear', 'TSH-001', 19.99, 200, 'https://example.com/tshirt.jpg', true)
ON CONFLICT (sku) DO NOTHING;

INSERT INTO catalog.products (id, category_id, name, description, sku, price, stock_quantity, image_url, is_active)
VALUES 
('dddddddd-dddd-dddd-dddd-dddddddddddd', '33333333-3333-3333-3333-333333333333', 'Smart Coffee Maker', 'Brew coffee automatically from your phone', 'CFM-001', 89.99, 15, 'https://example.com/coffeemaker.jpg', true)
ON CONFLICT (sku) DO NOTHING;
