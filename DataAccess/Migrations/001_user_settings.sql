CREATE TABLE IF NOT EXISTS user_settings (
    user_id INT NOT NULL,
    settings_json JSON NOT NULL,
    PRIMARY KEY (user_id),
    CONSTRAINT fk_user_settings_user FOREIGN KEY (user_id)
        REFERENCES `user` (user_id) ON DELETE CASCADE
) ENGINE=InnoDB;
