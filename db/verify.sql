-- Verification query to check counts and show sample rows for all tables
\echo '=== Table Row Counts ==='
SELECT 'identity.users' AS table_name, count(*) AS row_count FROM identity.users
UNION ALL
SELECT 'identity.refresh_tokens', count(*) FROM identity.refresh_tokens
UNION ALL
SELECT 'catalog.categories', count(*) FROM catalog.categories
UNION ALL
SELECT 'catalog.products', count(*) FROM catalog.products
UNION ALL
SELECT 'cart.carts', count(*) FROM cart.carts
UNION ALL
SELECT 'cart.cart_items', count(*) FROM cart.cart_items
UNION ALL
SELECT 'ordering.orders', count(*) FROM ordering.orders
UNION ALL
SELECT 'ordering.order_items', count(*) FROM ordering.order_items
UNION ALL
SELECT 'payment.payments', count(*) FROM payment.payments
UNION ALL
SELECT 'notification.notification_logs' AS table_name, count(*) AS row_count FROM notification.notification_logs
UNION ALL
SELECT 'delivery.deliveries', count(*) FROM delivery.deliveries;

\echo '=== Sample Users ==='
SELECT id, email, first_name, last_name, role, is_active FROM identity.users LIMIT 5;

\echo '=== Sample Categories & Products ==='
SELECT c.name as category, p.name, p.sku, p.price, p.stock_quantity FROM catalog.products p JOIN catalog.categories c ON p.category_id = c.id LIMIT 5;

\echo '=== Sample Carts ==='
SELECT * FROM cart.carts LIMIT 5;

\echo '=== Sample Orders ==='
SELECT id, user_id, status, total_amount, order_date FROM ordering.orders LIMIT 5;

\echo '=== Sample Payments ==='
SELECT * FROM payment.payments LIMIT 5;

\echo '=== Sample Notification Logs ==='
SELECT id, user_id, type, recipient, sent_at FROM notification.notification_logs LIMIT 5;

\echo '=== Sample Deliveries ==='
SELECT * FROM delivery.deliveries LIMIT 5;
