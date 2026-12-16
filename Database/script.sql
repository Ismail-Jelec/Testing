-- Kör med ett konto som får skapa databas/tabeller. Befintlig data raderas inte.
USE user06;

CREATE TABLE IF NOT EXISTS users (
    id INT AUTO_INCREMENT PRIMARY KEY,
    email VARCHAR(254) NOT NULL UNIQUE,
    password_hash VARCHAR(512) NOT NULL
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS auctions (
    id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(200) NOT NULL,
    end_time DATETIME(6) NOT NULL COMMENT 'UTC',
    seller_id INT NOT NULL,
    category VARCHAR(50) NOT NULL DEFAULT 'Övrigt',
    description VARCHAR(1000) NOT NULL DEFAULT '',
    start_price DECIMAL(12,2) NOT NULL DEFAULT 0,
    FOREIGN KEY (seller_id) REFERENCES users(id)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS bids (
    id INT AUTO_INCREMENT PRIMARY KEY,
    amount DECIMAL(12,2) NOT NULL,
    time DATETIME(6) NOT NULL COMMENT 'UTC',
    buyer_id INT NOT NULL,
    auction_id INT NOT NULL,
    FOREIGN KEY (buyer_id) REFERENCES users(id),
    FOREIGN KEY (auction_id) REFERENCES auctions(id),
    INDEX auction_amount (auction_id, amount)
) ENGINE=InnoDB;

-- Regel A4: en användare är admin om den finns i den här tabellen.
-- Egen tabell så att users inte behöver ändras. Admin skapas med SQL, det finns inget API för det.
CREATE TABLE IF NOT EXISTS admins (
    user_id INT PRIMARY KEY,
    FOREIGN KEY (user_id) REFERENCES users(id)
) ENGINE=InnoDB;

-- Regel R6: avbrutna auktioner. En rad per auktion, så samma auktion kan inte avbrytas två gånger.
CREATE TABLE IF NOT EXISTS auction_cancellations (
    auction_id INT PRIMARY KEY,
    cancelled_at DATETIME(6) NOT NULL COMMENT 'UTC',
    cancelled_by INT NOT NULL,
    FOREIGN KEY (auction_id) REFERENCES auctions(id),
    FOREIGN KEY (cancelled_by) REFERENCES users(id)
) ENGINE=InnoDB;