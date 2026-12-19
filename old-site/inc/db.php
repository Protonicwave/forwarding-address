<?php
$db = new PDO(getenv('DB_DSN'), getenv('DB_USER'), getenv('DB_PASSWORD'));

// Returns the rows a query finds. Values go in separately, so nothing typed by a visitor becomes SQL.
function rows($sql, $values)
{
    global $db;
    $query = $db->prepare($sql);
    $query->execute($values);
    return $query->fetchAll(PDO::FETCH_ASSOC);
}

function h($text)
{
    return htmlspecialchars($text);
}
